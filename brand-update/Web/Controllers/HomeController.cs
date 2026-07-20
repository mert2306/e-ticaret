using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Enes_eTicaret.Web.Models;
using Enes_eTicaret.Business.Abstract;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Enes_eTicaret.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Enes_eTicaret.Web.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IUrunService _urunService;
    private readonly IUrunKategoriService _urunKategoriService;
    private readonly IUrunMarkaService _urunMarkaService;
    private readonly Enes_eTicaret.DataAccess.Context.ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, IUrunService urunService, IUrunKategoriService urunKategoriService, IUrunMarkaService urunMarkaService, Enes_eTicaret.DataAccess.Context.ApplicationDbContext context)
    {
        _logger = logger;
        _urunService = urunService;
        _urunKategoriService = urunKategoriService;
        _urunMarkaService = urunMarkaService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new ShopViewModel
        {
            Urunler = await _urunService.GetPublishedAsync(),
            Kategoriler = await _urunKategoriService.GetActiveAsync(),
            Markalar = await _urunMarkaService.GetActiveAsync()
        };
        return View(model);
    }

    public IActionResult Gizlilik()
    {
        return View();
    }

    public IActionResult Hakkimizda()
    {
        return View();
    }

    public IActionResult HesapTemplate() => RedirectToAction("Login", "Hesap");

    public IActionResult Blog()
    {
        return View();
    }

    public IActionResult BlogSingle()
    {
        return View();
    }

    public IActionResult SepetTemplate() => RedirectToAction("Index", "Sepet");

    public IActionResult Odeme() => RedirectToAction("Basla", "Odeme");

    public IActionResult Iletisim()
    {
        return View();
    }

    public async Task<IActionResult> Kampanyalar()
    {
        var urunler = await _urunService.GetPublishedAsync();
        var model = new ShopViewModel
        {
            Urunler = urunler.Where(urun => urun.IsFeatured).ToList(),
            Kategoriler = await _urunKategoriService.GetActiveAsync()
        };

        if (model.Urunler.Count == 0)
            model.Urunler = urunler.Take(12).ToList();

        return View(model);
    }

    public async Task<IActionResult> Markalar() => View(await _urunMarkaService.GetActiveAsync());
    public IActionResult KargoTakibi() => View();
    public IActionResult Kvkk() => View();
    public IActionResult IptalIade() => View();
    public IActionResult MesafeliSatis() => View();

    public async Task<IActionResult> Magaza(int? kategoriId, int? markaId, string? q)
    {
        var urunler = await _urunService.GetPublishedAsync(kategoriId);
        if (markaId.HasValue)
            urunler = urunler.Where(urun => urun.UrunMarkaId == markaId.Value).ToList();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var arama = q.Trim();
            urunler = urunler
                .Where(urun => urun.Ad.Contains(arama, StringComparison.CurrentCultureIgnoreCase)
                    || (urun.UrunMarka?.Ad.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ?? false)
                    || (urun.Marka?.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ?? false)
                    || (urun.KisaAciklama?.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ?? false)
                    || (urun.UrunKategori?.Ad.Contains(arama, StringComparison.CurrentCultureIgnoreCase) ?? false))
                .ToList();
        }

        var model = new ShopViewModel
        {
            Urunler = urunler,
            Kategoriler = await _urunKategoriService.GetActiveAsync(),
            Markalar = await _urunMarkaService.GetActiveAsync(),
            SeciliKategoriId = kategoriId,
            SeciliMarkaId = markaId
        };
        ViewData["SearchTerm"] = q;
        ViewData["MetaDescription"] = "Enes Teknik ürünlerini ve teknik çözümlerini inceleyin.";
        return View(model);
    }

    public IActionResult UrunDetay()
    {
        return RedirectToAction(nameof(Magaza));
    }

    [HttpGet("/urun/{slug}")]
    public async Task<IActionResult> Urun(string slug)
    {
        var urun = await _urunService.GetPublishedBySlugAsync(slug);
        if (urun is null) return NotFound();

        ViewData["Title"] = string.IsNullOrWhiteSpace(urun.SeoBaslik) ? urun.Ad : urun.SeoBaslik;
        ViewData["UseExactTitle"] = true;
        ViewData["MetaDescription"] = string.IsNullOrWhiteSpace(urun.MetaAciklama) ? urun.KisaAciklama : urun.MetaAciklama;
        ViewData["MetaKeywords"] = urun.MetaAnahtarKelimeler;
        ViewData["CanonicalUrl"] = $"{Request.Scheme}://{Request.Host}/urun/{urun.Slug}";
        var imageUrl = urun.Gorseller.OrderByDescending(g => g.IsMainImage).ThenBy(g => g.Sira).FirstOrDefault()?.GorselUrl;
        ViewData["OgImage"] = string.IsNullOrWhiteSpace(imageUrl) ? null : $"{Request.Scheme}://{Request.Host}{imageUrl}";
        return View("UrunDetay", urun);
    }

    [HttpPost]
    public async Task<IActionResult> GelinceHaberVer(int urunId, string email)
    {
        var urun = await _urunService.GetPublishedAsync(null);
        var selectedUrun = urun.FirstOrDefault(u => u.Id == urunId);

        if (selectedUrun is null)
            return RedirectToAction(nameof(Magaza));

        if (selectedUrun.StokMiktari > 0)
        {
            TempData["SuccessMessage"] = "Ürün şu anda stokta. Sepetinize ekleyerek satın alabilirsiniz.";
            return Redirect($"/urun/{selectedUrun.Slug}");
        }

        email = email?.Trim().ToLowerInvariant() ?? string.Empty;
        if (!new EmailAddressAttribute().IsValid(email))
        {
            TempData["ErrorMessage"] = "Lütfen geçerli bir e-posta adresi girin.";
            return Redirect($"/urun/{selectedUrun.Slug}");
        }

        var exists = await _context.UrunStokBildirimleri
            .AnyAsync(notification => notification.UrunId == urunId
                && notification.Email == email
                && !notification.IsNotified);

        if (!exists)
        {
            _context.UrunStokBildirimleri.Add(new UrunStokBildirim
            {
                UrunId = urunId,
                Email = email,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }

        TempData["SuccessMessage"] = "Talebiniz alındı! Ürün stoklara girdiğinde size e-posta ile haber vereceğiz.";
        return Redirect($"/urun/{selectedUrun.Slug}");
    }

    [HttpPost]
    public async Task<IActionResult> YorumYap(int urunId, string yorumMetni, int puan)
    {
        var urun = await _urunService.GetByIdAsync(urunId);
        if (urun == null) return NotFound();

        if (string.IsNullOrWhiteSpace(yorumMetni) || puan < 1 || puan > 5)
        {
            TempData["ErrorMessage"] = "Lütfen geçerli bir yorum ve puan (1-5) girin.";
            return Redirect($"/urun/{urun.Slug}");
        }

        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (!int.TryParse(userId, out int parsedUserId)) return Unauthorized();

        var yeniYorum = new UrunYorum
        {
            UrunId = urunId,
            AppUserId = parsedUserId,
            YorumMetni = yorumMetni,
            Puan = puan,
            CreatedAt = DateTime.Now,
            IsApproved = true // Otomatik onaylanıyor (istenirse admin paneline taşınabilir)
        };

        _context.UrunYorumlari.Add(yeniYorum);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Değerlendirmeniz başarıyla eklendi, teşekkür ederiz!";
        return Redirect($"/urun/{urun.Slug}");
    }

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Sitemap()
    {
        var products = await _urunService.GetPublishedAsync();
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var xml = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");
        xml.Append($"<url><loc>{baseUrl}/Home/Magaza</loc><changefreq>weekly</changefreq><priority>0.8</priority></url>");
        foreach (var product in products)
        {
            var lastModified = (product.UpdatedAt ?? product.CreatedAt).ToString("yyyy-MM-dd");
            xml.Append($"<url><loc>{baseUrl}/urun/{product.Slug}</loc><lastmod>{lastModified}</lastmod><changefreq>weekly</changefreq><priority>0.7</priority></url>");
        }
        xml.Append("</urlset>");
        return Content(xml.ToString(), "application/xml", Encoding.UTF8);
    }

    [HttpGet("/robots.txt")]
    public IActionResult Robots() => Content($"User-agent: *\nAllow: /\nDisallow: /Admin\nSitemap: {Request.Scheme}://{Request.Host}/sitemap.xml", "text/plain");

    public IActionResult IstekListesiTemplate() => RedirectToAction("Index", "IstekListesi");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
