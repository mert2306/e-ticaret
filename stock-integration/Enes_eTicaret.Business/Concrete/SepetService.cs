using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.Business.Exceptions;
using Enes_eTicaret.DataAccess.Context;
using Enes_eTicaret.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Enes_eTicaret.Business.Concrete;

public class SepetService : ISepetService
{
    private readonly ApplicationDbContext _context;
    private readonly ICartSessionService _sessionService;

    public SepetService(ApplicationDbContext context, ICartSessionService sessionService)
    {
        _context = context;
        _sessionService = sessionService;
    }

    private async Task<Sepet> GetOrCreateCartInternalAsync(int? userId)
    {
        string sessionId = _sessionService.GetOrCreateSessionId();
        Sepet? cart = null;

        if (userId.HasValue)
        {
            cart = await _context.Sepetler
                .Include(s => s.SepetItemleri)
                .ThenInclude(si => si.Urun)
                .ThenInclude(u => u.Gorseller)
                .FirstOrDefaultAsync(s => s.AppUserId == userId.Value);
        }
        else
        {
            cart = await _context.Sepetler
                .Include(s => s.SepetItemleri)
                .ThenInclude(si => si.Urun)
                .ThenInclude(u => u.Gorseller)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.AppUserId == null);
        }

        if (cart == null)
        {
            cart = new Sepet
            {
                AppUserId = userId,
                SessionId = sessionId
            };
            _context.Sepetler.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<Sepet> GetCartAsync(int? userId)
    {
        return await GetOrCreateCartInternalAsync(userId);
    }

    public async Task<int> GetCartItemCountAsync(int? userId)
    {
        var cart = await GetOrCreateCartInternalAsync(userId);
        return cart.SepetItemleri.Sum(si => si.Miktar);
    }

    public async Task AddToCartAsync(int urunId, int miktar, int? userId)
    {
        if (miktar <= 0)
            throw new InvalidOperationException("Sepete eklenecek miktar en az 1 olmalıdır.");

        var cart = await GetOrCreateCartInternalAsync(userId);

        var existingItem = cart.SepetItemleri.FirstOrDefault(si => si.UrunId == urunId);
        var product = existingItem?.Urun ?? await _context.Urunler
            .FirstOrDefaultAsync(urun => urun.Id == urunId && !urun.IsDeleted);

        if (product is null || !product.IsActive || product.IsCatalogOnly)
            throw new StockValidationException(urunId, product?.Ad ?? "Seçilen ürün", miktar, 0);

        var requestedTotal = (existingItem?.Miktar ?? 0) + miktar;
        if (product.StokMiktari < requestedTotal)
            throw new StockValidationException(product.Id, product.Ad, requestedTotal, product.StokMiktari);

        if (existingItem != null)
        {
            existingItem.Miktar += miktar;
        }
        else
        {
            cart.SepetItemleri.Add(new SepetItem
            {
                UrunId = urunId,
                Miktar = miktar
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(int sepetItemId, int? userId)
    {
        var cart = await GetOrCreateCartInternalAsync(userId);
        var item = cart.SepetItemleri.FirstOrDefault(si => si.Id == sepetItemId);
        
        if (item != null)
        {
            _context.SepetItemleri.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateQuantityAsync(int sepetItemId, int miktar, int? userId)
    {
        if (miktar <= 0)
        {
            await RemoveFromCartAsync(sepetItemId, userId);
            return;
        }

        var cart = await GetOrCreateCartInternalAsync(userId);
        var item = cart.SepetItemleri.FirstOrDefault(si => si.Id == sepetItemId);
        
        if (item != null)
        {
            if (item.Urun.IsDeleted || !item.Urun.IsActive || item.Urun.IsCatalogOnly || item.Urun.StokMiktari < miktar)
                throw new StockValidationException(item.UrunId, item.Urun.Ad, miktar, Math.Max(0, item.Urun.StokMiktari));

            item.Miktar = miktar;
            await _context.SaveChangesAsync();
        }
    }

    public async Task ClearCartAsync(int? userId)
    {
        var cart = await GetOrCreateCartInternalAsync(userId);
        _context.SepetItemleri.RemoveRange(cart.SepetItemleri);
        await _context.SaveChangesAsync();
    }

    public async Task MergeGuestCartAsync(int userId)
    {
        string sessionId = _sessionService.GetOrCreateSessionId();

        var guestCart = await _context.Sepetler
            .Include(s => s.SepetItemleri)
            .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.AppUserId == null);

        if (guestCart == null || !guestCart.SepetItemleri.Any())
            return;

        var userCart = await _context.Sepetler
            .Include(s => s.SepetItemleri)
            .FirstOrDefaultAsync(s => s.AppUserId == userId);

        if (userCart == null)
        {
            // Kullanıcının sepeti yoksa misafir sepetini kullanıcının yap
            guestCart.AppUserId = userId;
        }
        else
        {
            // İki sepet de var, birleştir
            foreach (var guestItem in guestCart.SepetItemleri.ToList())
            {
                var existingItem = userCart.SepetItemleri.FirstOrDefault(si => si.UrunId == guestItem.UrunId);
                if (existingItem != null)
                {
                    existingItem.Miktar += guestItem.Miktar;
                }
                else
                {
                    guestItem.SepetId = userCart.Id;
                    userCart.SepetItemleri.Add(guestItem);
                }
            }
            
            _context.Sepetler.Remove(guestCart);
        }

        await _context.SaveChangesAsync();
    }
}
