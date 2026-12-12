using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace AracKiralamaSistemi.Helpers;

/// <summary>
/// Örnek verideki araçlar için sade bir "tanıtım kartı" fotoğrafı üretir.
/// Böylece uygulama ilk açıldığında fotoğraf alanı boş görünmez; kullanıcı
/// kendi fotoğrafını "Fotoğraf Seç" düğmesiyle değiştirebilir.
/// </summary>
public static class OrnekGorsel
{
    private const int Genislik = 480;
    private const int Yukseklik = 300;

    public static byte[] Uret(string marka, string model, string plaka, Color renk)
    {
        using var tuval = new Bitmap(Genislik, Yukseklik);
        using var cizim = Graphics.FromImage(tuval);
        cizim.SmoothingMode = SmoothingMode.AntiAlias;
        cizim.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        ArkaPlaniCiz(cizim, renk);
        AraciCiz(cizim);
        YazilariCiz(cizim, marka, model, plaka);

        using var akis = new MemoryStream();
        tuval.Save(akis, ImageFormat.Png);
        return akis.ToArray();
    }

    private static void ArkaPlaniCiz(Graphics cizim, Color renk)
    {
        var alan = new Rectangle(0, 0, Genislik, Yukseklik);
        using var firca = new LinearGradientBrush(alan, renk, ControlPaint.Dark(renk, 0.35f), 45f);
        cizim.FillRectangle(firca, alan);

        using var soluk = new SolidBrush(Color.FromArgb(28, Color.White));
        cizim.FillEllipse(soluk, Genislik - 190, -90, 300, 300);
        cizim.FillEllipse(soluk, -60, Yukseklik - 120, 190, 190);
    }

    private static void AraciCiz(Graphics cizim)
    {
        using var govde = new SolidBrush(Color.FromArgb(235, 15, 23, 42));

        using var altYol = YuvarlakYol(new Rectangle(70, 168, 340, 52), 20);
        cizim.FillPath(govde, altYol);

        var kabin = new[]
        {
            new PointF(150, 172),
            new PointF(188, 124),
            new PointF(300, 124),
            new PointF(342, 172)
        };
        cizim.FillPolygon(govde, kabin);

        using var cam = new SolidBrush(Color.FromArgb(150, 226, 232, 240));
        var onCam = new[]
        {
            new PointF(196, 132),
            new PointF(238, 132),
            new PointF(238, 168),
            new PointF(168, 168)
        };
        var arkaCam = new[]
        {
            new PointF(250, 132),
            new PointF(292, 132),
            new PointF(322, 168),
            new PointF(250, 168)
        };
        cizim.FillPolygon(cam, onCam);
        cizim.FillPolygon(cam, arkaCam);

        TekerCiz(cizim, 122, 206);
        TekerCiz(cizim, 318, 206);
    }

    private static void TekerCiz(Graphics cizim, int x, int y)
    {
        using var dis = new SolidBrush(Color.FromArgb(240, 15, 23, 42));
        using var ic = new SolidBrush(Color.FromArgb(203, 213, 225));

        cizim.FillEllipse(dis, x, y, 52, 52);
        cizim.FillEllipse(ic, x + 15, y + 15, 22, 22);
    }

    private static void YazilariCiz(Graphics cizim, string marka, string model, string plaka)
    {
        using var beyaz = new SolidBrush(Color.White);

        using var markaFont = new Font("Segoe UI Semibold", 15f);
        cizim.DrawString(marka.ToUpperInvariant(), markaFont, beyaz, 24, 22);

        using var modelFont = new Font("Segoe UI Semibold", 22f);
        cizim.DrawString(model, modelFont, beyaz, 22, 44);

        // Plaka etiketi
        var etiket = new Rectangle(22, Yukseklik - 54, 150, 34);
        using var etiketYolu = YuvarlakYol(etiket, 6);
        using var etiketFirca = new SolidBrush(Color.FromArgb(245, 255, 255, 255));
        cizim.FillPath(etiketFirca, etiketYolu);

        using var plakaFont = new Font("Segoe UI Semibold", 11f);
        using var koyu = new SolidBrush(Color.FromArgb(15, 23, 42));
        var olcu = cizim.MeasureString(plaka, plakaFont);
        cizim.DrawString(
            plaka,
            plakaFont,
            koyu,
            etiket.X + (etiket.Width - olcu.Width) / 2,
            etiket.Y + (etiket.Height - olcu.Height) / 2);
    }

    private static GraphicsPath YuvarlakYol(Rectangle alan, int yaricap)
    {
        var yol = new GraphicsPath();
        var cap = yaricap * 2;
        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
