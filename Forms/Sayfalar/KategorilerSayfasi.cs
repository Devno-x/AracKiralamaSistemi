using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Helpers;
using AracKiralamaSistemi.Services;

namespace AracKiralamaSistemi.Forms.Sayfalar;

public partial class KategorilerSayfasi : UserControl, IYenilenebilir
{
    private readonly KategoriService _kategoriService = new();
    private int _seciliId;
    private bool _listeleniyor;

    public KategorilerSayfasi()
    {
        InitializeComponent();

        BackColor = Tema.ArkaPlan;
        Tema.Kart(pnlSol);
        Tema.Kart(pnlSag);

        lblFormBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblListeBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblFormBaslik.ForeColor = Tema.Metin;
        lblListeBaslik.ForeColor = Tema.Metin;

        foreach (var etiket in new[] { lblFormAlt, lblAd, lblAciklama })
        {
            etiket.Font = new Font("Segoe UI", 9f);
            etiket.ForeColor = Tema.IkincilMetin;
        }

        lblFormAlt.Font = new Font("Segoe UI", 8.5f);
        lblSayi.ForeColor = Tema.IkincilMetin;

        Tema.Alan(txtAd);
        Tema.Alan(txtAciklama);

        Tema.BirincilButon(btnKaydet);
        Tema.IkincilButon(btnTemizle);
        Tema.TehlikeButonu(btnSil);

        Tema.Grid(dgvKategoriler);
        Tema.KolonEkle(dgvKategoriler, "Kategori", "Ad", 35);
        Tema.KolonEkle(dgvKategoriler, "Açıklama", "Aciklama", 65);

        dgvKategoriler.SelectionChanged += dgvKategoriler_SelectionChanged;
        dgvKategoriler.DataBindingComplete += (_, _) => dgvKategoriler.ClearSelection();
    }

    public void Yenile() => Listele();

    private void Listele()
    {
        try
        {
            _listeleniyor = true;
            Temizle();
            var liste = _kategoriService.Listele();
            dgvKategoriler.DataSource = liste;
            dgvKategoriler.ClearSelection();
            lblSayi.Text = $"{liste.Count} kategori";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kategori listesi yüklenemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _listeleniyor = false;
        }
    }

    private void dgvKategoriler_SelectionChanged(object? sender, EventArgs e)
    {
        if (_listeleniyor || !dgvKategoriler.Focused || dgvKategoriler.SelectedRows.Count == 0)
        {
            return;
        }

        if (dgvKategoriler.CurrentRow?.DataBoundItem is not Kategori kategori)
        {
            return;
        }

        _seciliId = kategori.Id;
        btnKaydet.Text = "Güncelle";
        lblFormAlt.Text = "Seçili kategoriyi düzenliyorsunuz.";
        txtAd.Text = kategori.Ad;
        txtAciklama.Text = kategori.Aciklama;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            _kategoriService.Kaydet(new Kategori
            {
                Id = _seciliId,
                Ad = txtAd.Text,
                Aciklama = txtAciklama.Text
            });

            MessageBox.Show("Kategori kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Listele();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kategori kaydedilemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliId == 0)
        {
            MessageBox.Show("Lütfen listeden silinecek kategoriyi seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cevap = MessageBox.Show($"'{txtAd.Text}' kategorisini silmek istiyor musunuz?",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _kategoriService.Sil(_seciliId);
            Temizle();
            Listele();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kategori silinemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => Temizle();

    private void Temizle()
    {
        _seciliId = 0;
        btnKaydet.Text = "Kaydet";
        lblFormAlt.Text = "Araç gruplarını buradan yönetebilirsiniz.";
        txtAd.Clear();
        txtAciklama.Clear();
        dgvKategoriler.ClearSelection();
    }
}
