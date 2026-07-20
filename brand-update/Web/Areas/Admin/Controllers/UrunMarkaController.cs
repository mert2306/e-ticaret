using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.Entities.Models;
using Enes_eTicaret.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Enes_eTicaret.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UrunMarkaController : Controller
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long MaxImageSize = 5 * 1024 * 1024;

    private readonly IUrunMarkaService _markaService;
    private readonly IWebHostEnvironment _environment;

    public UrunMarkaController(IUrunMarkaService markaService, IWebHostEnvironment environment)
    {
        _markaService = markaService;
        _environment = environment;
    }

    public async Task<IActionResult> Index() => View(await _markaService.GetAllAsync());

    public IActionResult Create() => View(new UrunMarka { IsActive = true, IsFeatured = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Slug,Aciklama,IsActive,IsFeatured,Sira")] UrunMarka marka, IFormFile? gorsel)
    {
        PrepareModelState(marka);
        ValidateImage(gorsel);
        if (!ModelState.IsValid) return View(marka);

        if (gorsel is not null)
            marka.GorselUrl = await FileHelper.UploadImageAsync(gorsel, "markalar", _environment.WebRootPath);

        await _markaService.CreateAsync(marka);
        TempData["SuccessMessage"] = "Marka oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue) return NotFound();
        var marka = await _markaService.GetByIdAsync(id.Value);
        return marka is null ? NotFound() : View(marka);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Slug,Aciklama,IsActive,IsFeatured,Sira")] UrunMarka marka, IFormFile? gorsel)
    {
        if (id != marka.Id) return NotFound();
        var existing = await _markaService.GetByIdAsync(id);
        if (existing is null) return NotFound();

        PrepareModelState(marka);
        ValidateImage(gorsel);
        marka.GorselUrl = existing.GorselUrl;
        if (!ModelState.IsValid) return View(marka);

        string? newImageUrl = null;
        if (gorsel is not null)
        {
            newImageUrl = await FileHelper.UploadImageAsync(gorsel, "markalar", _environment.WebRootPath);
            marka.GorselUrl = newImageUrl;
        }

        if (!await _markaService.UpdateAsync(marka))
        {
            if (newImageUrl is not null) FileHelper.DeleteImage(newImageUrl, "markalar", _environment.WebRootPath);
            return NotFound();
        }

        if (newImageUrl is not null)
            FileHelper.DeleteImage(existing.GorselUrl, "markalar", _environment.WebRootPath);

        TempData["SuccessMessage"] = "Marka güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var marka = await _markaService.GetByIdAsync(id);
        if (marka is null) return NotFound();

        if (!await _markaService.DeleteAsync(id))
        {
            TempData["ErrorMessage"] = "Bu markaya bağlı ürünler bulunduğu için marka silinemedi.";
        }
        else
        {
            FileHelper.DeleteImage(marka.GorselUrl, "markalar", _environment.WebRootPath);
            TempData["SuccessMessage"] = "Marka silindi.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void PrepareModelState(UrunMarka marka)
    {
        if (string.IsNullOrWhiteSpace(marka.Slug))
            ModelState.Remove(nameof(UrunMarka.Slug));
        ModelState.Remove(nameof(UrunMarka.GorselUrl));
        ModelState.Remove(nameof(UrunMarka.Urunler));
    }

    private void ValidateImage(IFormFile? file)
    {
        if (file is null) return;
        var extension = Path.GetExtension(file.FileName);
        if (!AllowedExtensions.Contains(extension))
            ModelState.AddModelError("gorsel", "Yalnızca JPG, PNG, WEBP veya GIF yüklenebilir.");
        if (file.Length <= 0 || file.Length > MaxImageSize)
            ModelState.AddModelError("gorsel", "Marka görseli 5 MB'dan küçük olmalıdır.");
        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            ModelState.AddModelError("gorsel", "Dosya geçerli bir görsel değildir.");
    }
}
