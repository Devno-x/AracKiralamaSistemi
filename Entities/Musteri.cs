namespace AracKiralamaSistemi.Entities;

/// <summary>
/// Kiralama yapan müşteri. Bir müşterinin birden çok kiralaması olabilir.
/// </summary>
public class Musteri : BaseEntity
{
    public string AdSoyad { get; set; } = string.Empty;
    public string TcNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string EhliyetNo { get; set; } = string.Empty;

    public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();
}
