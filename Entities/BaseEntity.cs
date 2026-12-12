namespace AracKiralamaSistemi.Entities;

/// <summary>
/// Tüm tabloların ortak alanlarını taşıyan soyut temel sınıf.
/// Doğrudan nesnesi üretilemez; kalıtım ile ortak davranış sağlar.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
