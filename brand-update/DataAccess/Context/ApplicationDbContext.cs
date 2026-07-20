using Enes_eTicaret.Entities.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Enes_eTicaret.DataAccess.Context;

public class ApplicationDbContext : IdentityDbContext<AppUser, AppRole, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<FinanceTransaction> FinanceTransactions { get; set; } = null!;
    public DbSet<UrunYorum> UrunYorumlari { get; set; } = null!;
    public DbSet<Proposal> Proposals { get; set; } = null!;
    public DbSet<ProposalItem> ProposalItems { get; set; } = null!;
    public DbSet<ProposalEmailLog> ProposalEmailLogs { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<UrunKategori> UrunKategorileri { get; set; } = null!;
    public DbSet<UrunMarka> Markalar { get; set; } = null!;
    public DbSet<Urun> Urunler { get; set; } = null!;
    public DbSet<UrunGorsel> UrunGorselleri { get; set; } = null!;
    public DbSet<UrunStokBildirim> UrunStokBildirimleri { get; set; } = null!;

    public DbSet<Sepet> Sepetler { get; set; } = null!;
    public DbSet<SepetItem> SepetItemleri { get; set; } = null!;
    public DbSet<Favori> Favoriler { get; set; } = null!;
    public DbSet<FavoriItem> FavoriItemleri { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);



        builder.Entity<UrunKategori>()
            .HasIndex(k => k.Slug)
            .IsUnique();

        // Üst kategori → Alt kategoriler (self-referencing hiyerarşi)
        builder.Entity<UrunKategori>()
            .HasOne(k => k.UstKategori)
            .WithMany(k => k.AltKategoriler)
            .HasForeignKey(k => k.UstKategoriId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<UrunKategori>()
            .HasMany(k => k.Urunler)
            .WithOne(u => u.UrunKategori)
            .HasForeignKey(u => u.UrunKategoriId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<UrunKategori>()
            .HasOne(k => k.OlusturanKullanici)
            .WithMany(u => u.OlusturduguUrunKategorileri)
            .HasForeignKey(k => k.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Urun>()
            .HasIndex(u => u.Slug)
            .IsUnique();

        builder.Entity<UrunMarka>()
            .HasIndex(marka => marka.Slug)
            .IsUnique();

        builder.Entity<UrunMarka>()
            .HasMany(marka => marka.Urunler)
            .WithOne(urun => urun.UrunMarka)
            .HasForeignKey(urun => urun.UrunMarkaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Urun>()
            .HasMany(u => u.Gorseller)
            .WithOne(g => g.Urun)
            .HasForeignKey(g => g.UrunId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Urun>()
            .HasOne(u => u.OlusturanKullanici)
            .WithMany(k => k.OlusturduguUrunler)
            .HasForeignKey(u => u.OlusturanKullaniciId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<UrunStokBildirim>()
            .HasOne(b => b.Urun)
            .WithMany(u => u.StokBildirimleri)
            .HasForeignKey(b => b.UrunId)
            .OnDelete(DeleteBehavior.Cascade);

        
        builder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItem>()
            .HasOne(oi => oi.Urun)
            .WithMany(u => u.OrderItems)
            .HasForeignKey(oi => oi.UrunId)
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.Entity<Proposal>()
            .HasMany(p => p.ProposalItems)
            .WithOne(pi => pi.Proposal)
            .HasForeignKey(pi => pi.ProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Proposal>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Proposals)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Proposal>()
            .HasOne(p => p.ConvertedOrder)
            .WithMany()
            .HasForeignKey(p => p.ConvertedOrderId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Proposal>()
            .HasOne(p => p.ConvertedInvoiceTransaction)
            .WithMany()
            .HasForeignKey(p => p.ConvertedInvoiceTransactionId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<ProposalEmailLog>()
            .HasOne(l => l.Proposal)
            .WithMany(p => p.EmailLogs)
            .HasForeignKey(l => l.ProposalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProposalItem>()
            .HasOne(pi => pi.Urun)
            .WithMany(p => p.ProposalItems)
            .HasForeignKey(pi => pi.UrunId)
            .OnDelete(DeleteBehavior.SetNull);

        
        builder.Entity<FinanceTransaction>()
            .HasOne(f => f.Customer)
            .WithMany(c => c.FinanceTransactions)
            .HasForeignKey(f => f.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.Entity<Proposal>().Ignore(p => p.DiscountAmount);
        builder.Entity<Proposal>().Ignore(p => p.DiscountedTotal);
        builder.Entity<Proposal>().Ignore(p => p.TaxAmount);
        builder.Entity<Proposal>().Ignore(p => p.TotalAmount);
        builder.Entity<ProposalItem>().Ignore(pi => pi.DiscountAmount);
        builder.Entity<ProposalItem>().Ignore(pi => pi.TotalPrice);

        
        builder.Entity<Urun>().Property(u => u.Fiyat).HasColumnType("decimal(18,2)");
        builder.Entity<Order>().Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
        builder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Entity<OrderItem>().Property(oi => oi.Quantity).HasColumnType("decimal(18,3)");
        builder.Entity<FinanceTransaction>().Property(f => f.Amount).HasColumnType("decimal(18,2)");
        builder.Entity<FinanceTransaction>().Property(f => f.PaidAmount).HasColumnType("decimal(18,2)");
        builder.Entity<Proposal>().Property(p => p.SubTotal).HasColumnType("decimal(18,2)");
        builder.Entity<Proposal>().Property(p => p.DiscountRate).HasColumnType("decimal(5,2)");
        builder.Entity<Proposal>().Property(p => p.TaxRate).HasColumnType("decimal(5,2)");
        builder.Entity<ProposalItem>().Property(pi => pi.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Entity<ProposalItem>().Property(pi => pi.Quantity).HasColumnType("decimal(18,3)");
        builder.Entity<ProposalItem>().Property(pi => pi.DiscountRate).HasColumnType("decimal(5,2)");

        // Sepet Ayarları
        builder.Entity<Sepet>()
            .HasOne(s => s.AppUser)
            .WithOne(u => u.Sepet)
            .HasForeignKey<Sepet>(s => s.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SepetItem>()
            .HasOne(si => si.Sepet)
            .WithMany(s => s.SepetItemleri)
            .HasForeignKey(si => si.SepetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SepetItem>()
            .HasOne(si => si.Urun)
            .WithMany(u => u.SepetItemleri)
            .HasForeignKey(si => si.UrunId)
            .OnDelete(DeleteBehavior.Cascade);

        // Favori Ayarları
        builder.Entity<Favori>()
            .HasOne(f => f.AppUser)
            .WithOne(u => u.Favori)
            .HasForeignKey<Favori>(f => f.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FavoriItem>()
            .HasOne(fi => fi.Favori)
            .WithMany(f => f.FavoriItemleri)
            .HasForeignKey(fi => fi.FavoriId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FavoriItem>()
            .HasOne(fi => fi.Urun)
            .WithMany(u => u.FavoriItemleri)
            .HasForeignKey(fi => fi.UrunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
