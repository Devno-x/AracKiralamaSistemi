namespace AracKiralamaSistemi.Entities;

/// <summary>
/// Araç ile müşteriyi buluşturan kiralama hareketi.
/// </summary>
public class Kiralama : BaseEntity
{
    public int AracId { get; set; }
    public int MusteriId { get; set; }
    public DateTime AlisTarihi { get; set; }
    public DateTime TeslimTarihi { get; set; }
    public int ToplamGun { get; set; }
    public decimal ToplamTutar { get; set; }
    public KiralamaDurumu Durum { get; set; } = KiralamaDurumu.Aktif;

    public Arac Arac { get; set; } = null!;
    public Musteri Musteri { get; set; } = null!;

    /// <summary>
    /// İki tarih arasındaki gün sayısını en az 1 olacak şekilde hesaplar.
    /// </summary>
    public static int GunHesapla(DateTime alis, DateTime teslim)
        => Math.Max(1, (teslim.Date - alis.Date).Days);
}
