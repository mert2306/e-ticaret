namespace Enes_eTicaret.Business.Exceptions;

public sealed class StockValidationException : InvalidOperationException
{
    public int UrunId { get; }
    public string UrunAdi { get; }
    public int TalepEdilenMiktar { get; }
    public int MevcutStok { get; }

    public StockValidationException(int urunId, string urunAdi, int talepEdilenMiktar, int mevcutStok)
        : base(BuildMessage(urunAdi, talepEdilenMiktar, mevcutStok))
    {
        UrunId = urunId;
        UrunAdi = urunAdi;
        TalepEdilenMiktar = talepEdilenMiktar;
        MevcutStok = mevcutStok;
    }

    private static string BuildMessage(string urunAdi, int talepEdilenMiktar, int mevcutStok)
    {
        if (mevcutStok <= 0)
            return $"{urunAdi} şu anda stokta yok. Ürün detayından 'Gelince haber ver' talebi oluşturabilirsiniz.";

        return $"{urunAdi} için en fazla {mevcutStok} adet satın alabilirsiniz. Talep edilen miktar: {talepEdilenMiktar}.";
    }
}
