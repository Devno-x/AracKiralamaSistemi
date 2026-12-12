namespace AracKiralamaSistemi.Services;

/// <summary>
/// Formlardan gelen değerlerin temel iş kurallarını tek yerde kontrol eder.
/// </summary>
public static class Dogrulama
{
    public static void BosOlamaz(string? deger, string alanAdi)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            throw new IsKuraliException($"{alanAdi} boş bırakılamaz.");
        }
    }

    public static void TcNoGecerliMi(string? tc)
    {
        if (string.IsNullOrWhiteSpace(tc) || tc.Length != 11 || !tc.All(char.IsDigit))
        {
            throw new IsKuraliException("T.C. kimlik numarası 11 haneli rakamlardan oluşmalıdır.");
        }
    }

    public static void PozitifOlmalidir(decimal deger, string alanAdi)
    {
        if (deger <= 0)
        {
            throw new IsKuraliException($"{alanAdi} sıfırdan büyük olmalıdır.");
        }
    }
}
