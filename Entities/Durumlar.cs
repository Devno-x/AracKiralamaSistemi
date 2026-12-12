namespace AracKiralamaSistemi.Entities;

public enum AracDurumu
{
    Musait = 1,
    Kirada = 2,
    Bakimda = 3
}

public enum KiralamaDurumu
{
    Aktif = 1,
    Tamamlandi = 2,
    Iptal = 3
}

/// <summary>
/// Enum değerlerini ekranda okunur Türkçe metne çeviren uzantı metotları.
/// </summary>
public static class DurumUzantilari
{
    public static string Metin(this AracDurumu durum) => durum switch
    {
        AracDurumu.Musait => "Müsait",
        AracDurumu.Kirada => "Kirada",
        AracDurumu.Bakimda => "Bakımda",
        _ => durum.ToString()
    };

    public static string Metin(this KiralamaDurumu durum) => durum switch
    {
        KiralamaDurumu.Aktif => "Aktif",
        KiralamaDurumu.Tamamlandi => "Tamamlandı",
        KiralamaDurumu.Iptal => "İptal",
        _ => durum.ToString()
    };
}
