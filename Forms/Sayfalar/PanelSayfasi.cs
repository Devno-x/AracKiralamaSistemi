using AracKiralamaSistemi.Helpers;
using AracKiralamaSistemi.Services;

namespace AracKiralamaSistemi.Forms.Sayfalar;

public partial class PanelSayfasi : UserControl, IYenilenebilir
{
    private readonly PanelService _panelService = new();

    public PanelSayfasi()
    {
        InitializeComponent();

        BackColor = Tema.ArkaPlan;
        lblBaslik.Font = Tema.BaslikFont;
        lblBaslik.ForeColor = Tema.Metin;
        lblAltBaslik.Font = Tema.AltBaslikFont;
        lblAltBaslik.ForeColor = Tema.IkincilMetin;

        foreach (var kart in new[] { pnlKart1, pnlKart2, pnlKart3, pnlKart4, pnlSonKiralamalar })
        {
            Tema.Kart(kart);
        }

        KartBasligi(lblKart1Baslik, Tema.Vurgu);
        KartBasligi(lblKart2Baslik, Tema.Basari);
        KartBasligi(lblKart3Baslik, Tema.Uyari);
        KartBasligi(lblKart4Baslik, Color.FromArgb(124, 58, 237));

        foreach (var deger in new[] { lblKart1Deger, lblKart2Deger, lblKart3Deger, lblKart4Deger })
        {
            deger.Font = Tema.KartDegerFont;
            deger.ForeColor = Tema.Metin;
        }

        foreach (var alt in new[] { lblKart1Alt, lblKart2Alt, lblKart3Alt, lblKart4Alt })
        {
            alt.ForeColor = Tema.IkincilMetin;
        }

        lblSonBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblSonBaslik.ForeColor = Tema.Metin;
        lblSonAlt.ForeColor = Tema.IkincilMetin;

        Tema.Grid(dgvSonKiralamalar);
        Tema.KolonEkle(dgvSonKiralamalar, "Araç", "Arac", 26);
        Tema.KolonEkle(dgvSonKiralamalar, "Müşteri", "Musteri", 20);
        Tema.KolonEkle(dgvSonKiralamalar, "Alış", "AlisTarihi", 12, "dd.MM.yyyy");
        Tema.KolonEkle(dgvSonKiralamalar, "Teslim", "TeslimTarihi", 12, "dd.MM.yyyy");
        Tema.KolonEkle(dgvSonKiralamalar, "Gün", "ToplamGun", 7);
        Tema.KolonEkle(dgvSonKiralamalar, "Tutar (₺)", "ToplamTutar", 13, "N0");
        Tema.KolonEkle(dgvSonKiralamalar, "Durum", "Durum", 10);

        dgvSonKiralamalar.CellFormatting += (_, e) => DurumRengi(dgvSonKiralamalar, e);
        dgvSonKiralamalar.DataBindingComplete += (_, _) => dgvSonKiralamalar.ClearSelection();
    }

    public void Yenile()
    {
        try
        {
            var ozet = _panelService.Ozet();

            lblKart1Deger.Text = ozet.ToplamArac.ToString();
            lblKart2Deger.Text = ozet.MusaitArac.ToString();
            lblKart3Deger.Text = ozet.KiradaArac.ToString();
            lblKart4Deger.Text = ozet.BuAyGelir.ToString("N0") + " ₺";

            dgvSonKiralamalar.DataSource = ozet.SonKiralamalar.ToList();
            dgvSonKiralamalar.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Panel verileri yüklenemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void KartBasligi(Label etiket, Color renk)
    {
        etiket.Font = new Font("Segoe UI Semibold", 8.5f);
        etiket.ForeColor = renk;
    }

    private static void DurumRengi(DataGridView grid, DataGridViewCellFormattingEventArgs e)
    {
        if (grid.Columns[e.ColumnIndex].DataPropertyName != nameof(Models.KiralamaListeDto.Durum))
        {
            return;
        }

        var metin = e.Value?.ToString();

        e.CellStyle!.ForeColor = metin switch
        {
            "Aktif" => Tema.Vurgu,
            "Tamamlandı" => Tema.Basari,
            "İptal" => Tema.Tehlike,
            _ => Tema.Metin
        };
        e.CellStyle.Font = new Font("Segoe UI Semibold", 9f);
    }
}
