using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.Business.Exceptions;
using Enes_eTicaret.DataAccess.Context;
using Enes_eTicaret.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Enes_eTicaret.Business.Concrete;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Urun)
            .OrderByDescending(o => o.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Urun)
                    .ThenInclude(u => u.Gorseller)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> CreateAsync(Order order)
    {
        if (order.OrderItems.Count == 0)
            throw new InvalidOperationException("Ürün içermeyen bir sipariş oluşturulamaz.");

        order.OrderNumber = GenerateOrderNumber();
        order.CreatedAt = DateTime.UtcNow;
        order.UpdatedAt = DateTime.UtcNow;

        var requestedItems = order.OrderItems
            .GroupBy(item => item.UrunId)
            .Select(group => new
            {
                UrunId = group.Key,
                Quantity = group.Sum(item => item.Quantity)
            })
            .ToList();

        foreach (var item in requestedItems)
        {
            if (item.Quantity <= 0 || item.Quantity != decimal.Truncate(item.Quantity) || item.Quantity > int.MaxValue)
                throw new InvalidOperationException("Sipariş ürün miktarı geçersiz.");
        }

        var productIds = requestedItems.Select(item => item.UrunId).ToList();
        var products = await _context.Urunler
            .AsNoTracking()
            .Where(product => productIds.Contains(product.Id))
            .Select(product => new
            {
                product.Id,
                product.Ad,
                product.StokMiktari,
                product.IsActive,
                product.IsDeleted,
                product.IsCatalogOnly
            })
            .ToDictionaryAsync(product => product.Id);

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            foreach (var requestedItem in requestedItems)
            {
                var requestedQuantity = checked((int)requestedItem.Quantity);

                if (!products.TryGetValue(requestedItem.UrunId, out var product)
                    || product.IsDeleted
                    || !product.IsActive
                    || product.IsCatalogOnly)
                {
                    var productName = product?.Ad ?? "Seçilen ürün";
                    throw new StockValidationException(requestedItem.UrunId, productName, requestedQuantity, 0);
                }

                var affectedRows = await _context.Urunler
                    .Where(current => current.Id == requestedItem.UrunId
                        && !current.IsDeleted
                        && current.IsActive
                        && !current.IsCatalogOnly
                        && current.StokMiktari >= requestedQuantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(current => current.StokMiktari, current => current.StokMiktari - requestedQuantity)
                        .SetProperty(current => current.UpdatedAt, DateTime.UtcNow));

                if (affectedRows != 1)
                {
                    var currentStock = await _context.Urunler
                        .Where(current => current.Id == requestedItem.UrunId && !current.IsDeleted)
                        .Select(current => (int?)current.StokMiktari)
                        .FirstOrDefaultAsync() ?? 0;

                    throw new StockValidationException(product.Id, product.Ad, requestedQuantity, currentStock);
                }
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int id, OrderStatus status, string? trackingNumber = null)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order is null) return false;
        order.Status = status;
        if (!string.IsNullOrWhiteSpace(trackingNumber))
            order.TrackingNumber = trackingNumber;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetCountByStatusAsync(OrderStatus status)
    {
        return await _context.Orders.CountAsync(o => o.Status == status);
    }

    private static string GenerateOrderNumber()
    {
        var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomPart = Random.Shared.Next(1000, 9999);
        return $"ENS-{datePart}-{randomPart}";
    }
}
