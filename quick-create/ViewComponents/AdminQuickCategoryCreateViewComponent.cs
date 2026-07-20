using Enes_eTicaret.Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Enes_eTicaret.Web.ViewComponents;

public class AdminQuickCategoryCreateViewComponent : ViewComponent
{
    private readonly IUrunKategoriService _kategoriService;

    public AdminQuickCategoryCreateViewComponent(IUrunKategoriService kategoriService)
    {
        _kategoriService = kategoriService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var rootCategories = (await _kategoriService.GetActiveAsync())
            .Where(category => category.UstKategoriId is null)
            .OrderBy(category => category.Sira)
            .ThenBy(category => category.Ad)
            .ToList();

        return View(rootCategories);
    }
}
