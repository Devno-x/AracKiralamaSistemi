namespace AracKiralamaSistemi.Entities;

/// <summary>
/// Kiralanabilir araç. Kategori ile çok-bir, kiralamalar ile bir-çok ilişkisi vardır.
/// </summary>
public class Arac : BaseEntity
{
    public int KategoriId { get; set; }
    public string Plaka { get; set; } = string.Empty;
    public string Marka { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Yil { get; set; }
    public decimal GunlukUcret { get; set; }
    public AracDurumu Durum { get; set; } = AracDurumu.Musait;

    /// <summary>Araç fotoğrafı. Veritabanında <c>varbinary(max)</c> olarak saklanır.</summary>
    public byte[]? Resim { get; set; }

    public Kategori Kategori { get; set; } = null!;
    public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();
}
