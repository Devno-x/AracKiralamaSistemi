namespace AracKiralamaSistemi.Entities;

/// <summary>
/// Araç kategorisi. Bir kategoride birden çok araç olabilir (1:N).
/// </summary>
public class Kategori : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;

    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();
}
