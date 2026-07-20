using Enes_eTicaret.Entities.Models;

namespace Enes_eTicaret.Web.Models;

public class ShopViewModel
{
    public IReadOnlyList<Urun> Urunler { get; set; } = [];
    public IReadOnlyList<UrunKategori> Kategoriler { get; set; } = [];
    public IReadOnlyList<UrunMarka> Markalar { get; set; } = [];
    public int? SeciliKategoriId { get; set; }
    public int? SeciliMarkaId { get; set; }
}
