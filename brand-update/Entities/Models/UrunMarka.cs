using System.ComponentModel.DataAnnotations;

namespace Enes_eTicaret.Entities.Models;

public class UrunMarka : BaseEntity
{
    [Required(ErrorMessage = "Marka adı zorunludur.")]
    [StringLength(120)]
    public string Ad { get; set; } = string.Empty;

    [StringLength(140)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Aciklama { get; set; }

    [StringLength(500)]
    public string? GorselUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = true;
    public int Sira { get; set; }

    public virtual ICollection<Urun> Urunler { get; set; } = new List<Urun>();
}
