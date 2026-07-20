using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.DataAccess.Context;
using Enes_eTicaret.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Enes_eTicaret.Business.Concrete;

public class UrunService : IUrunService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailSender _emailSender;

    public UrunService(ApplicationDbContext context, IEmailSender emailSender)
    {
        _context = context;
        _emailSender = emailSender;
    }

    public async Task<IReadOnlyList<Urun>> GetAllAsync() => await BaseQuery()
        .OrderBy(u => u.Sira).ThenByDescending(u => u.CreatedAt)
        .ToListAsync();

    public Task<Urun?> GetByIdAsync(int id) => BaseQuery().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<IReadOnlyList<Urun>> GetPublishedAsync(int? kategoriId = null)
    {
        var query = BaseQuery().Where(u => u.IsActive && !u.IsCatalogOnly && u.UrunKategori.IsActive && !u.UrunKategori.IsDeleted);
        if (kategoriId.HasValue)
            query = query.Where(u => u.UrunKategoriId == kategoriId.Value);

        return await query.OrderByDescending(u => u.IsFeatured).ThenBy(u => u.Sira).ThenByDescending(u => u.CreatedAt).ToListAsync();
    }

    public Task<Urun?> GetPublishedBySlugAsync(string slug) => BaseQuery()
        .FirstOrDefaultAsync(u => u.Slug == slug && u.IsActive && !u.IsCatalogOnly && u.UrunKategori.IsActive && !u.UrunKategori.IsDeleted);

    public async Task CreateAsync(Urun urun)
    {
        urun.Marka = await GetBrandNameAsync(urun.UrunMarkaId);
        urun.Slug = await UniqueSlugAsync(urun.Slug, urun.Ad);
        NormalizeMainImage(urun.Gorseller);
        _context.Urunler.Add(urun);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Urun urun)
    {
        var existing = await _context.Urunler.FirstOrDefaultAsync(u => u.Id == urun.Id && !u.IsDeleted);
        if (existing is null) return false;

        int oldStok = existing.StokMiktari;

        existing.Ad = urun.Ad;
        existing.UrunMarkaId = urun.UrunMarkaId;
        existing.Marka = await GetBrandNameAsync(urun.UrunMarkaId);
        existing.Slug = await UniqueSlugAsync(urun.Slug, urun.Ad, urun.Id);
        existing.KisaAciklama = urun.KisaAciklama;
        existing.Aciklama = urun.Aciklama;
        existing.Fiyat = urun.Fiyat;
        existing.StokMiktari = urun.StokMiktari;
        existing.IsActive = urun.IsActive;
        existing.IsFeatured = urun.IsFeatured;
        existing.IsCatalogOnly = urun.IsCatalogOnly;
        existing.Sira = urun.Sira;
        existing.SeoBaslik = urun.SeoBaslik;
        existing.MetaAciklama = urun.MetaAciklama;
        existing.MetaAnahtarKelimeler = urun.MetaAnahtarKelimeler;
        existing.UrunKategoriId = urun.UrunKategoriId;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        if (oldStok <= 0 && existing.StokMiktari > 0)
        {
            await ProcessStockNotificationsAsync(existing);
        }

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var urun = await _context.Urunler.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        if (urun is null) return false;
        urun.IsDeleted = true;
        urun.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateStockAsync(int id, int quantityChange)
    {
        var existing = await _context.Urunler.FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        if (existing is null) return false;
        
        int oldStok = existing.StokMiktari;
        existing.StokMiktari += quantityChange;
        if (existing.StokMiktari < 0) existing.StokMiktari = 0;
        
        await _context.SaveChangesAsync();
        
        if (oldStok <= 0 && existing.StokMiktari > 0)
        {
            await ProcessStockNotificationsAsync(existing);
        }

        return true;
    }

    public async Task<bool> AddImagesAsync(int urunId, IEnumerable<UrunGorsel> gorseller)
    {
        if (!await _context.Urunler.AnyAsync(u => u.Id == urunId && !u.IsDeleted)) return false;
        var images = gorseller.ToList();
        if (images.Count == 0) return true;

        var hasMain = await _context.UrunGorselleri.AnyAsync(g => g.UrunId == urunId && !g.IsDeleted && g.IsMainImage);
        for (var index = 0; index < images.Count; index++)
        {
            images[index].UrunId = urunId;
            images[index].IsMainImage = !hasMain && index == 0;
        }
        _context.UrunGorselleri.AddRange(images);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<UrunGorsel?> DeleteImageAsync(int urunId, int gorselId)
    {
        var image = await _context.UrunGorselleri.FirstOrDefaultAsync(g => g.Id == gorselId && g.UrunId == urunId && !g.IsDeleted);
        if (image is null) return null;

        var wasMain = image.IsMainImage;
        _context.UrunGorselleri.Remove(image);
        if (wasMain)
        {
            var replacement = await _context.UrunGorselleri
                .Where(g => g.UrunId == urunId && g.Id != gorselId && !g.IsDeleted)
                .OrderBy(g => g.Sira).ThenBy(g => g.Id).FirstOrDefaultAsync();
            if (replacement is not null) replacement.IsMainImage = true;
        }
        await _context.SaveChangesAsync();
        return image;
    }

    public async Task<bool> UpdateImageAsync(int urunId, int gorselId, string? altMetin, int sira, bool isMainImage)
    {
        var image = await _context.UrunGorselleri.FirstOrDefaultAsync(g => g.Id == gorselId && g.UrunId == urunId && !g.IsDeleted);
        if (image is null) return false;

        if (isMainImage)
        {
            await _context.UrunGorselleri.Where(g => g.UrunId == urunId && !g.IsDeleted)
                .ExecuteUpdateAsync(setters => setters.SetProperty(g => g.IsMainImage, false));
            image.IsMainImage = true;
            _context.Entry(image).Property(g => g.IsMainImage).IsModified = true;
        }
        image.AltMetin = string.IsNullOrWhiteSpace(altMetin) ? null : altMetin.Trim();
        image.Sira = sira;
        image.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    private IQueryable<Urun> BaseQuery() => _context.Urunler.AsNoTracking()
        .AsSplitQuery()
        .Where(u => !u.IsDeleted)
        .Include(u => u.UrunKategori)
        .Include(u => u.UrunMarka)
        .Include(u => u.OlusturanKullanici)
        .Include(u => u.Yorumlar.Where(y => y.IsApproved).OrderByDescending(y => y.CreatedAt)).ThenInclude(y => y.AppUser)
        .Include(u => u.Gorseller.Where(g => !g.IsDeleted).OrderByDescending(g => g.IsMainImage).ThenBy(g => g.Sira));

    private async Task<string> UniqueSlugAsync(string? requestedSlug, string ad, int? currentId = null)
    {
        var baseSlug = SlugHelper.Normalize(requestedSlug, ad);
        var slug = baseSlug;
        var suffix = 2;
        while (await _context.Urunler.AnyAsync(u => u.Slug == slug && u.Id != currentId))
            slug = $"{baseSlug}-{suffix++}";
        return slug;
    }

    private static void NormalizeMainImage(ICollection<UrunGorsel> images)
    {
        if (images.Count == 0) return;
        var mainFound = false;
        foreach (var image in images.OrderBy(g => g.Sira))
        {
            image.IsMainImage = !mainFound && (image.IsMainImage || !images.Any(g => g.IsMainImage));
            if (image.IsMainImage) mainFound = true;
        }
    }

    private Task<string?> GetBrandNameAsync(int? brandId) => brandId.HasValue
        ? _context.Markalar.Where(marka => marka.Id == brandId.Value && !marka.IsDeleted).Select(marka => marka.Ad).FirstOrDefaultAsync()
        : Task.FromResult<string?>(null);

    private async Task ProcessStockNotificationsAsync(Urun urun)
    {
        var notifications = await _context.UrunStokBildirimleri
            .Where(b => b.UrunId == urun.Id && !b.IsNotified)
            .ToListAsync();
            
        if (notifications.Any())
        {
            string subject = $"Müjde! {urun.Ad} Tekrar Stoklarda!";
            string htmlMessage = $@"
                <h3>İlgilendiğiniz Ürün Stoklara Girdi!</h3>
                <p>Beklediğiniz <strong>{urun.Ad}</strong> ürünü an itibarıyla stoklarımıza eklenmiştir.</p>
                <p>Tükenmeden almak için sitemizi ziyaret edin!</p>
            ";

            foreach (var note in notifications)
            {
                await _emailSender.SendEmailAsync(note.Email, subject, htmlMessage);
                note.IsNotified = true;
                note.NotifiedAt = DateTime.Now;
            }
            await _context.SaveChangesAsync();
        }
    }
}
