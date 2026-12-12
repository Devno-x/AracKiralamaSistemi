namespace AracKiralamaSistemi.Data;

/// <summary>
/// Tek noktadan yönetilen SQL Server bağlantı bilgisi.
/// Sunucu adı farklıysa yalnızca buradaki değeri değiştirmek yeterlidir.
/// </summary>
public static class Baglanti
{
    public const string Metin =
        @"Server=.\SQLEXPRESS;Database=AracKiralamaSistemiDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
}
