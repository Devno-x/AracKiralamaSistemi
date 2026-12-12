using System.Drawing.Drawing2D;
using AracKiralamaSistemi.Services;
using System.Drawing.Imaging;

namespace AracKiralamaSistemi.Helpers;

/// <summary>
/// Araç fotoğraflarını okuma, küçültme ve ekranda gösterme işlerini tek yerde toplar.
/// Formlar yalnızca bu yardımcıyı çağırır; dosya ve görüntü ayrıntılarını bilmez (SoC).
/// </summary>
public static class ResimYardimcisi
{
    /// <summary>Seçilebilecek en büyük dosya boyutu (bayt).</summary>
    public const long EnBuyukDosyaBoyutu = 6 * 1024 * 1024;

    /// <summary>Kaydedilen fotoğrafın en uzun kenarı (piksel).</summary>
    private const int EnBuyukKenar = 900;

    private const long JpegKalitesi = 85L;

    private static readonly string[] DesteklenenUzantilar =
        { ".jpg", ".jpeg", ".png", ".bmp" };

    /// <summary>Dosya seçicide gösterilecek filtre.</summary>
    public const string DosyaFiltresi =
        "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

    /// <summary>
    /// Seçilen dosyayı doğrular, gerekirse küçültür ve veritabanına yazılacak baytlara çevirir.
    /// </summary>
    public static byte[] Oku(string dosyaYolu)
    {
        var uzanti = Path.GetExtension(dosyaYolu).ToLowerInvariant();
        if (!DesteklenenUzantilar.Contains(uzanti))
        {
            throw new IsKuraliException("Sadece JPG, JPEG, PNG veya BMP biçiminde bir fotoğraf seçin.");
        }

        var boyut = new FileInfo(dosyaYolu).Length;
        if (boyut > EnBuyukDosyaBoyutu)
        {
            throw new IsKuraliException("Fotoğraf 6 MB'tan büyük olamaz. Lütfen daha küçük bir resim seçin.");
        }

        using var kaynak = Image.FromFile(dosyaYolu);
        using var kucuk = Kucult(kaynak);
        using var akis = new MemoryStream();
        kucuk.Save(akis, JpegKodlayici(), KodlayiciParametreleri());
        return akis.ToArray();
    }

    /// <summary>Veritabanındaki baytları ekranda gösterilecek resme çevirir.</summary>
    public static Image? Gorsel(byte[]? veri)
    {
        if (veri is null || veri.Length == 0)
        {
            return null;
        }

        using var akis = new MemoryStream(veri);
        using var gecici = Image.FromStream(akis);
        return new Bitmap(gecici);
    }

    private static Bitmap Kucult(Image kaynak)
    {
        var oran = Math.Min(
            1d,
            Math.Min((double)EnBuyukKenar / kaynak.Width, (double)EnBuyukKenar / kaynak.Height));

        var genislik = Math.Max(1, (int)Math.Round(kaynak.Width * oran));
        var yukseklik = Math.Max(1, (int)Math.Round(kaynak.Height * oran));

        var hedef = new Bitmap(genislik, yukseklik);
        using var cizim = Graphics.FromImage(hedef);
        cizim.SmoothingMode = SmoothingMode.HighQuality;
        cizim.InterpolationMode = InterpolationMode.HighQualityBicubic;
        cizim.PixelOffsetMode = PixelOffsetMode.HighQuality;

        // Saydam PNG'lerde arka plan siyah olmasın diye beyaz zemin kullanılır.
        cizim.Clear(Color.White);
        cizim.DrawImage(kaynak, 0, 0, genislik, yukseklik);
        return hedef;
    }

    private static ImageCodecInfo JpegKodlayici() =>
        ImageCodecInfo.GetImageEncoders().First(k => k.FormatID == ImageFormat.Jpeg.Guid);

    private static EncoderParameters KodlayiciParametreleri()
    {
        var parametreler = new EncoderParameters(1);
        parametreler.Param[0] = new EncoderParameter(Encoder.Quality, JpegKalitesi);
        return parametreler;
    }
}
