using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.Entities.Models;
using Enes_eTicaret.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

namespace Enes_eTicaret.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UrunController : Controller
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long MaxImageSize = 8 * 1024 * 1024;
    private const long MaxBrandImageSize = 5 * 1024 * 1024;

    private readonly IUrunService _urunService;
    private readonly IUrunKategoriService _kategoriService;
    private readonly IUrunMarkaService _markaService;
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<AppUser> _userManager;

    public UrunController(IUrunService urunService, IUrunKategoriService kategoriService, IUrunMarkaService markaService, IWebHostEnvironment environment, UserManager<AppUser> userManager)
    {
        _urunService = urunService;
        _kategoriService = kategoriService;
        _markaService = markaService;
        _environment = environment;
        _userManager = userManager;
    }
     
    public async Task<IActionResult> Index() => 
        View(await _urunService.GetAllAsync());

    public async Task<IActionResult> Create()
    {
        await PopulateFormOptionsAsync();
        return View(new Urun { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Ad,UrunMarkaId,Slug,KisaAciklama,Aciklama,Fiyat,StokMiktari,IsActive,IsFeatured,IsCatalogOnly,Sira,SeoBaslik,MetaAciklama,MetaAnahtarKelimeler,UrunKategoriId")] Urun urun,
        List<IFormFile>? gorseller)
    {
        PrepareModelState(urun);
        ValidateImages(gorseller);
        if (!await CategoryIsValidAsync(urun.UrunKategoriId))
            ModelState.AddModelError(nameof(Urun.UrunKategoriId), "Geçerli ve aktif bir ürün kategorisi seçiniz.");
        if (!await BrandIsValidAsync(urun.UrunMarkaId))
            ModelState.AddModelError(nameof(Urun.UrunMarkaId), "Geçerli ve aktif bir marka seçiniz.");

        if (!ModelState.IsValid)
        {
            await PopulateFormOptionsAsync(urun.UrunKategoriId, urun.UrunMarkaId);
            return View(urun);
        }

        var currentAdmin = await _userManager.GetUserAsync(User);
        if (currentAdmin is null) return Challenge();

        urun.Gorseller = await UploadImagesAsync(gorseller, urun.Ad);
        urun.OlusturanKullaniciId = currentAdmin.Id;
        await _urunService.CreateAsync(urun);
        TempData["SuccessMessage"] = "Ürün oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue) return NotFound();
        var urun = await _urunService.GetByIdAsync(id.Value);
        if (urun is null) return NotFound();
        await PopulateFormOptionsAsync(urun.UrunKategoriId, urun.UrunMarkaId);
        return View(urun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Ad,UrunMarkaId,Slug,KisaAciklama,Aciklama,Fiyat,StokMiktari,IsActive,IsFeatured,IsCatalogOnly,Sira,SeoBaslik,MetaAciklama,MetaAnahtarKelimeler,UrunKategoriId")] Urun urun,
        List<IFormFile>? gorseller)
    {
        if (id != urun.Id) return NotFound();
        PrepareModelState(urun);
        ValidateImages(gorseller);
        if (!await CategoryIsValidAsync(urun.UrunKategoriId))
            ModelState.AddModelError(nameof(Urun.UrunKategoriId), "Geçerli ve aktif bir ürün kategorisi seçiniz.");
        if (!await BrandIsValidAsync(urun.UrunMarkaId))
            ModelState.AddModelError(nameof(Urun.UrunMarkaId), "Geçerli ve aktif bir marka seçiniz.");

        if (!ModelState.IsValid)
        {
            var existing = await _urunService.GetByIdAsync(id);
            urun.Gorseller = existing?.Gorseller ?? new List<UrunGorsel>();
            await PopulateFormOptionsAsync(urun.UrunKategoriId, urun.UrunMarkaId);
            return View(urun);
        }

        if (!await _urunService.UpdateAsync(urun)) return NotFound();
        var uploaded = await UploadImagesAsync(gorseller, urun.Ad);
        await _urunService.AddImagesAsync(urun.Id, uploaded);
        TempData["SuccessMessage"] = "Ürün güncellendi.";
        return RedirectToAction(nameof(Edit), new { id = urun.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _urunService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Ürün silindi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateImage(int urunId, int gorselId, string? altMetin, int sira, bool isMainImage)
    {
        if (!await _urunService.UpdateImageAsync(urunId, gorselId, altMetin, sira, isMainImage)) return NotFound();
        TempData["SuccessMessage"] = "Görsel bilgileri güncellendi.";
        return RedirectToAction(nameof(Edit), new { id = urunId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(int urunId, int gorselId)
    {
        var image = await _urunService.DeleteImageAsync(urunId, gorselId);
        if (image is null) return NotFound();
        FileHelper.DeleteImage(image.GorselUrl, "urunler", _environment.WebRootPath);
        TempData["SuccessMessage"] = "Görsel silindi.";
        return RedirectToAction(nameof(Edit), new { id = urunId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreateCategory(string? ad, int? ustKategoriId, string? aciklama, int sira = 0)
    {
        ad = ad?.Trim();
        if (string.IsNullOrWhiteSpace(ad) || ad.Length > 150)
            return BadRequest(new { success = false, message = "Kategori adı zorunludur ve en fazla 150 karakter olabilir." });

        var allCategories = await _kategoriService.GetAllAsync();
        if (ustKategoriId.HasValue && !allCategories.Any(category => category.Id == ustKategoriId.Value && category.UstKategoriId is null && category.IsActive))
            return BadRequest(new { success = false, message = "Geçerli ve aktif bir üst kategori seçin." });

        var existing = allCategories.FirstOrDefault(category =>
            category.UstKategoriId == ustKategoriId &&
            category.Ad.Equals(ad, StringComparison.CurrentCultureIgnoreCase));
        if (existing is not null)
        {
            if (!existing.IsActive)
                return BadRequest(new { success = false, message = "Bu kategori daha önce oluşturulmuş ancak pasif durumda." });
            return Json(new { success = true, id = existing.Id, name = existing.Ad, message = "Mevcut kategori seçildi." });
        }

        var currentAdmin = await _userManager.GetUserAsync(User);
        if (currentAdmin is null)
            return Unauthorized(new { success = false, message = "Oturumunuz sona ermiş. Lütfen yeniden giriş yapın." });

        var category = new UrunKategori
        {
            Ad = ad,
            Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
            UstKategoriId = ustKategoriId,
            IsActive = true,
            Sira = sira,
            OlusturanKullaniciId = currentAdmin.Id
        };
        await _kategoriService.CreateAsync(category);
        return Json(new { success = true, id = category.Id, name = category.Ad, message = "Kategori oluşturuldu ve seçildi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickCreateBrand(string? ad, string? aciklama, int sira, bool isFeatured, IFormFile? gorsel)
    {
        ad = ad?.Trim();
        if (string.IsNullOrWhiteSpace(ad) || ad.Length > 120)
            return BadRequest(new { success = false, message = "Marka adı zorunludur ve en fazla 120 karakter olabilir." });

        var existing = (await _markaService.GetAllAsync())
            .FirstOrDefault(brand => brand.Ad.Equals(ad, StringComparison.CurrentCultureIgnoreCase));
        if (existing is not null)
        {
            if (!existing.IsActive)
                return BadRequest(new { success = false, message = "Bu marka daha önce oluşturulmuş ancak pasif durumda." });
            return Json(new { success = true, id = existing.Id, name = existing.Ad, message = "Mevcut marka seçildi." });
        }

        var imageError = ValidateQuickBrandImage(gorsel);
        if (imageError is not null)
            return BadRequest(new { success = false, message = imageError });

        string? imageUrl = null;
        try
        {
            if (gorsel is not null)
                imageUrl = await FileHelper.UploadImageAsync(gorsel, "markalar", _environment.WebRootPath);

            var brand = new UrunMarka
            {
                Ad = ad,
                Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim(),
                GorselUrl = imageUrl,
                IsActive = true,
                IsFeatured = isFeatured,
                Sira = sira
            };
            await _markaService.CreateAsync(brand);
            return Json(new { success = true, id = brand.Id, name = brand.Ad, message = "Marka oluşturuldu ve seçildi." });
        }
        catch
        {
            FileHelper.DeleteImage(imageUrl, "markalar", _environment.WebRootPath);
            return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = "Marka oluşturulurken bir sorun oluştu." });
        }
    }

    private async Task PopulateCategoriesAsync(int? selectedId = null)
    {
        var categories = await _kategoriService.GetActiveAsync();
        ViewData["UrunKategoriId"] = new SelectList(categories, "Id", "Ad", selectedId);
    }

    private async Task PopulateFormOptionsAsync(int? selectedCategoryId = null, int? selectedBrandId = null)
    {
        await PopulateCategoriesAsync(selectedCategoryId);
        ViewData["UrunMarkaId"] = new SelectList(await _markaService.GetActiveAsync(), "Id", "Ad", selectedBrandId);
    }

    private async Task<bool> CategoryIsValidAsync(int id) => (await _kategoriService.GetActiveAsync()).Any(k => k.Id == id);
    private async Task<bool> BrandIsValidAsync(int? id) => id.HasValue && (await _markaService.GetActiveAsync()).Any(marka => marka.Id == id.Value);

    private void PrepareModelState(Urun urun)
    {
        // Slug isteğe bağlıdır; boşsa servis ürün adından otomatik üretir.
        if (string.IsNullOrWhiteSpace(urun.Slug))
            ModelState.Remove(nameof(Urun.Slug));

        ModelState.Remove(nameof(Urun.UrunKategori));
        ModelState.Remove(nameof(Urun.UrunMarka));
        ModelState.Remove(nameof(Urun.Gorseller));
        ModelState.Remove(nameof(Urun.OlusturanKullanici));
        ModelState.Remove(nameof(Urun.OlusturanKullaniciId));
    }

    private void ValidateImages(IEnumerable<IFormFile>? files)
    {
        foreach (var file in files ?? [])
        {
            var extension = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(extension))
                ModelState.AddModelError("gorseller", $"{file.FileName}: Yalnızca JPG, PNG, WEBP veya GIF yüklenebilir.");
            if (file.Length <= 0 || file.Length > MaxImageSize)
                ModelState.AddModelError("gorseller", $"{file.FileName}: Görsel boyutu 8 MB'dan küçük olmalıdır.");
            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError("gorseller", $"{file.FileName}: Dosya geçerli bir görsel değil.");
        }
    }

    private static string? ValidateQuickBrandImage(IFormFile? file)
    {
        if (file is null) return null;
        if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName)))
            return "Marka görseli JPG, PNG, WEBP veya GIF formatında olmalıdır.";
        if (file.Length <= 0 || file.Length > MaxBrandImageSize)
            return "Marka görseli 5 MB'dan küçük olmalıdır.";
        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return "Seçilen dosya geçerli bir görsel değildir.";
        return null;
    }

    private async Task<ICollection<UrunGorsel>> UploadImagesAsync(IEnumerable<IFormFile>? files, string urunAdi)
    {
        var images = new List<UrunGorsel>();
        var order = 0;
        foreach (var file in files ?? [])
        {
            images.Add(new UrunGorsel
            {
                GorselUrl = await FileHelper.UploadImageAsync(file, "urunler", _environment.WebRootPath),
                AltMetin = urunAdi,
                Sira = order++,
                IsMainImage = images.Count == 0
            });
        }
        return images;
    }
}
