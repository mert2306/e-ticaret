using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.DataAccess.Context;
using Enes_eTicaret.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Enes_eTicaret.Business.Concrete;

public class UrunMarkaService : IUrunMarkaService
{
    private const string CacheKey = "ActiveProductBrands";
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public UrunMarkaService(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<IReadOnlyList<UrunMarka>> GetAllAsync() => await _context.Markalar
        .AsNoTracking()
        .Where(marka => !marka.IsDeleted)
        .Include(marka => marka.Urunler.Where(urun => !urun.IsDeleted))
        .OrderBy(marka => marka.Sira)
        .ThenBy(marka => marka.Ad)
        .ToListAsync();

    public async Task<IReadOnlyList<UrunMarka>> GetActiveAsync()
    {
        if (!_cache.TryGetValue(CacheKey, out IReadOnlyList<UrunMarka>? markalar))
        {
            markalar = await _context.Markalar
                .AsNoTracking()
                .Where(marka => !marka.IsDeleted && marka.IsActive)
                .Include(marka => marka.Urunler.Where(urun => !urun.IsDeleted && urun.IsActive))
                .OrderByDescending(marka => marka.IsFeatured)
                .ThenBy(marka => marka.Sira)
                .ThenBy(marka => marka.Ad)
                .ToListAsync();

            _cache.Set(CacheKey, markalar, TimeSpan.FromMinutes(30));
        }

        return markalar ?? [];
    }

    public Task<UrunMarka?> GetByIdAsync(int id) => _context.Markalar
        .AsNoTracking()
        .Include(marka => marka.Urunler.Where(urun => !urun.IsDeleted))
        .FirstOrDefaultAsync(marka => marka.Id == id && !marka.IsDeleted);

    public async Task CreateAsync(UrunMarka marka)
    {
        marka.Ad = marka.Ad.Trim();
        marka.Slug = await UniqueSlugAsync(marka.Slug, marka.Ad);
        _context.Markalar.Add(marka);
        await _context.SaveChangesAsync();
        _cache.Remove(CacheKey);
    }

    public async Task<bool> UpdateAsync(UrunMarka marka)
    {
        var existing = await _context.Markalar.FirstOrDefaultAsync(item => item.Id == marka.Id && !item.IsDeleted);
        if (existing is null) return false;

        existing.Ad = marka.Ad.Trim();
        existing.Slug = await UniqueSlugAsync(marka.Slug, marka.Ad, marka.Id);
        existing.Aciklama = marka.Aciklama;
        existing.GorselUrl = marka.GorselUrl;
        existing.IsActive = marka.IsActive;
        existing.IsFeatured = marka.IsFeatured;
        existing.Sira = marka.Sira;
        existing.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        await _context.Urunler
            .Where(urun => urun.UrunMarkaId == marka.Id && !urun.IsDeleted)
            .ExecuteUpdateAsync(setters => setters.SetProperty(urun => urun.Marka, existing.Ad));

        _cache.Remove(CacheKey);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var marka = await _context.Markalar.FirstOrDefaultAsync(item => item.Id == id && !item.IsDeleted);
        if (marka is null) return false;
        if (await _context.Urunler.AnyAsync(urun => urun.UrunMarkaId == id && !urun.IsDeleted)) return false;

        marka.IsDeleted = true;
        marka.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _cache.Remove(CacheKey);
        return true;
    }

    private async Task<string> UniqueSlugAsync(string? requestedSlug, string ad, int? currentId = null)
    {
        var baseSlug = SlugHelper.Normalize(requestedSlug, ad);
        var slug = baseSlug;
        var suffix = 2;
        while (await _context.Markalar.AnyAsync(marka => marka.Slug == slug && marka.Id != currentId))
            slug = $"{baseSlug}-{suffix++}";
        return slug;
    }
}
