using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Helpers;
using AracKiralamaSistemi.Models;
using AracKiralamaSistemi.Services;

namespace AracKiralamaSistemi.Forms.Sayfalar;

public partial class MusterilerSayfasi : UserControl, IYenilenebilir
{
    private readonly MusteriService _musteriService = new();
    private int _seciliId;
    private bool _listeleniyor;

    public MusterilerSayfasi()
    {
        InitializeComponent();

        BackColor = Tema.ArkaPlan;
        Tema.Kart(pnlSol);
        Tema.Kart(pnlSag);

        lblFormBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblListeBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblFormBaslik.ForeColor = Tema.Metin;
        lblListeBaslik.ForeColor = Tema.Metin;

        foreach (var etiket in new[] { lblFormAlt, lblAdSoyad, lblTcNo, lblTelefon, lblEhliyet, lblArama })
        {
            etiket.Font = new Font("Segoe UI", 9f);
            etiket.ForeColor = Tema.IkincilMetin;
        }

        lblFormAlt.Font = new Font("Segoe UI", 8.5f);
        lblSayi.ForeColor = Tema.IkincilMetin;

        foreach (var kutu in new[] { txtAdSoyad, txtTcNo, txtTelefon, txtEhliyet, txtArama })
        {
            Tema.Alan(kutu);
        }

        Tema.BirincilButon(btnKaydet);
        Tema.IkincilButon(btnTemizle);
        Tema.TehlikeButonu(btnSil);

        Tema.Grid(dgvMusteriler);
        Tema.KolonEkle(dgvMusteriler, "Ad Soyad", "AdSoyad", 28);
        Tema.KolonEkle(dgvMusteriler, "T.C. Kimlik", "TcNo", 20);
        Tema.KolonEkle(dgvMusteriler, "Telefon", "Telefon", 20);
        Tema.KolonEkle(dgvMusteriler, "Ehliyet No", "EhliyetNo", 16);

        dgvMusteriler.SelectionChanged += dgvMusteriler_SelectionChanged;
        dgvMusteriler.DataBindingComplete += (_, _) => dgvMusteriler.ClearSelection();
        txtArama.TextChanged += (_, _) => Listele();
    }

    public void Yenile() => Listele();

    private void Listele()
    {
        try
        {
            _listeleniyor = true;
            Temizle();
            var liste = _musteriService.Listele(txtArama.Text);
            dgvMusteriler.DataSource = liste;
            dgvMusteriler.ClearSelection();
            lblSayi.Text = $"{liste.Count} müşteri";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Müşteri listesi yüklenemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _listeleniyor = false;
        }
    }

    private void dgvMusteriler_SelectionChanged(object? sender, EventArgs e)
    {
        if (_listeleniyor || !dgvMusteriler.Focused || dgvMusteriler.SelectedRows.Count == 0)
        {
            return;
        }

        if (dgvMusteriler.CurrentRow?.DataBoundItem is not MusteriListeDto musteri)
        {
            return;
        }

        _seciliId = musteri.Id;
        btnKaydet.Text = "Güncelle";
        lblFormAlt.Text = "Seçili müşteriyi düzenliyorsunuz.";
        txtAdSoyad.Text = musteri.AdSoyad;
        txtTcNo.Text = musteri.TcNo;
        txtTelefon.Text = musteri.Telefon;
        txtEhliyet.Text = musteri.EhliyetNo;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            _musteriService.Kaydet(new Musteri
            {
                Id = _seciliId,
                AdSoyad = txtAdSoyad.Text,
                TcNo = txtTcNo.Text,
                Telefon = txtTelefon.Text,
                EhliyetNo = txtEhliyet.Text
            });

            MessageBox.Show("Müşteri bilgileri kaydedildi.", "Bilgi",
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
            MessageBox.Show("Müşteri kaydedilemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliId == 0)
        {
            MessageBox.Show("Lütfen listeden silinecek müşteriyi seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cevap = MessageBox.Show($"'{txtAdSoyad.Text}' müşterisini silmek istiyor musunuz?",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _musteriService.Sil(_seciliId);
            Temizle();
            Listele();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Müşteri silinemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => Temizle();

    private void Temizle()
    {
        _seciliId = 0;
        btnKaydet.Text = "Kaydet";
        lblFormAlt.Text = "Yeni kayıt ekleyin veya listeden seçin.";
        txtAdSoyad.Clear();
        txtTcNo.Clear();
        txtTelefon.Clear();
        txtEhliyet.Clear();
        dgvMusteriler.ClearSelection();
    }
}
