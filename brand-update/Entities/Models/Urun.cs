using System.ComponentModel.DataAnnotations;

namespace Enes_eTicaret.Entities.Models;

public class Urun : BaseEntity
{
    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(200)]
    public string Ad { get; set; } = string.Empty;

    [StringLength(220)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Marka adı en fazla 100 karakter olabilir.")]
    public string? Marka { get; set; }

    public int? UrunMarkaId { get; set; }
    public virtual UrunMarka? UrunMarka { get; set; }

    [StringLength(500)]
    public string? KisaAciklama { get; set; }

    public string? Aciklama { get; set; }

    [Range(0, 999999999, ErrorMessage = "Fiyat sıfırdan küçük olamaz.")]
    public decimal Fiyat { get; set; }

    public int StokMiktari { get; set; } = 0;

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public bool IsCatalogOnly { get; set; }

    public int Sira { get; set; }

    [StringLength(70, ErrorMessage = "SEO başlığı en fazla 70 karakter olabilir.")]
    public string? SeoBaslik { get; set; }

    [StringLength(160, ErrorMessage = "Meta açıklaması en fazla 160 karakter olabilir.")]
    public string? MetaAciklama { get; set; }

    [StringLength(500)]
    public string? MetaAnahtarKelimeler { get; set; }

    public int UrunKategoriId { get; set; }
    public virtual UrunKategori UrunKategori { get; set; } = null!;

    public int? OlusturanKullaniciId { get; set; }
    public virtual AppUser? OlusturanKullanici { get; set; }

    public virtual ICollection<UrunGorsel> Gorseller { get; set; } = new List<UrunGorsel>();
    public virtual ICollection<UrunYorum> Yorumlar { get; set; } = new List<UrunYorum>();
    public virtual ICollection<SepetItem> SepetItemleri { get; set; } = new List<SepetItem>();
    public virtual ICollection<FavoriItem> FavoriItemleri { get; set; } = new List<FavoriItem>();
    public virtual ICollection<ProposalItem> ProposalItems { get; set; } = new List<ProposalItem>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<UrunStokBildirim> StokBildirimleri { get; set; } = new List<UrunStokBildirim>();
}
