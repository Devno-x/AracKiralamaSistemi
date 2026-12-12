namespace AracKiralamaSistemi.Services;

/// <summary>
/// İş kuralları ihlal edildiğinde fırlatılan, kullanıcıya doğrudan gösterilebilir hata.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj)
    {
    }
}
