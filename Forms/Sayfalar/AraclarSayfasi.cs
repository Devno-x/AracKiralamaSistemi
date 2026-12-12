using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Helpers;
using AracKiralamaSistemi.Models;
using AracKiralamaSistemi.Services;

namespace AracKiralamaSistemi.Forms.Sayfalar;

public partial class AraclarSayfasi : UserControl, IYenilenebilir
{
    private sealed record DurumSecenegi(AracDurumu Deger, string Ad);

    private readonly AracService _aracService = new();
    private int _seciliId;
    private bool _listeleniyor;
    private byte[]? _seciliResim;

    public AraclarSayfasi()
    {
        InitializeComponent();

        BackColor = Tema.ArkaPlan;
        Tema.Kart(pnlSol);
        Tema.Kart(pnlSag);

        lblFormBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblListeBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblFormBaslik.ForeColor = Tema.Metin;
        lblListeBaslik.ForeColor = Tema.Metin;

        foreach (var etiket in new[] { lblFormAlt, lblPlaka, lblMarka, lblModel, lblYil, lblUcret, lblKategori, lblDurum, lblResim, lblArama })
        {
            etiket.Font = new Font("Segoe UI", 9f);
            etiket.ForeColor = Tema.IkincilMetin;
        }

        lblFormAlt.Font = new Font("Segoe UI", 8.5f);
        lblSayi.ForeColor = Tema.IkincilMetin;

        foreach (var kutu in new[] { txtPlaka, txtMarka, txtModel, txtArama })
        {
            Tema.Alan(kutu);
        }

        foreach (var secim in new[] { cmbKategori, cmbDurum })
        {
            Tema.Secim(secim);
        }

        nudYil.Font = Tema.AlanFont;
        nudYil.Maximum = DateTime.Today.Year + 1;
        nudUcret.Font = Tema.AlanFont;

        Tema.BirincilButon(btnKaydet);
        Tema.IkincilButon(btnTemizle);
        Tema.TehlikeButonu(btnSil);
        Tema.IkincilButon(btnResimSec);
        Tema.IkincilButon(btnResimKaldir);

        Tema.Grid(dgvAraclar);
        Tema.ResimKolonu(dgvAraclar, "Fotoğraf", nameof(AracListeDto.Resim), 64);
        Tema.KolonEkle(dgvAraclar, "Plaka", "Plaka", 18);
        Tema.KolonEkle(dgvAraclar, "Marka", "Marka", 12);
        Tema.KolonEkle(dgvAraclar, "Model", "Model", 17);
        Tema.KolonEkle(dgvAraclar, "Yıl", "Yil", 8);
        Tema.KolonEkle(dgvAraclar, "Kategori", "Kategori", 12);
        Tema.KolonEkle(dgvAraclar, "Ücret", "GunlukUcret", 10, "N0");
        Tema.KolonEkle(dgvAraclar, "Durum", "Durum", 11);

        dgvAraclar.SelectionChanged += dgvAraclar_SelectionChanged;
        dgvAraclar.DataBindingComplete += (_, _) => dgvAraclar.ClearSelection();
        dgvAraclar.CellFormatting += (_, e) => DurumRengi(dgvAraclar, e);
        txtArama.TextChanged += (_, _) => Listele();
    }

    public void Yenile()
    {
        KategorileriYukle();
        Listele();
    }

    private void KategorileriYukle()
    {
        var secili = cmbKategori.SelectedValue as int?;

        cmbKategori.DataSource = _aracService.Kategoriler();
        cmbKategori.DisplayMember = "Ad";
        cmbKategori.ValueMember = "Id";
        cmbKategori.SelectedIndex = -1;

        if (secili is > 0)
        {
            cmbKategori.SelectedValue = secili;
        }

        cmbDurum.DataSource = Enum.GetValues<AracDurumu>()
            .Select(d => new DurumSecenegi(d, d.Metin()))
            .ToList();
        cmbDurum.DisplayMember = "Ad";
        cmbDurum.ValueMember = "Deger";
        cmbDurum.SelectedValue = AracDurumu.Musait;

        if (_seciliId == 0)
        {
            nudYil.Value = Math.Clamp(DateTime.Today.Year, (int)nudYil.Minimum, (int)nudYil.Maximum);
        }
    }

    private void Listele()
    {
        try
        {
            _listeleniyor = true;
            Temizle();
            var liste = _aracService.Listele(txtArama.Text);
            dgvAraclar.DataSource = liste;
            dgvAraclar.ClearSelection();
            lblSayi.Text = $"{liste.Count} araç";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Araç listesi yüklenemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _listeleniyor = false;
        }
    }

    private void dgvAraclar_SelectionChanged(object? sender, EventArgs e)
    {
        if (_listeleniyor || !dgvAraclar.Focused || dgvAraclar.SelectedRows.Count == 0)
        {
            return;
        }

        if (dgvAraclar.CurrentRow?.DataBoundItem is not AracListeDto arac)
        {
            return;
        }

        _seciliId = arac.Id;
        btnKaydet.Text = "Güncelle";
        lblFormAlt.Text = "Seçili aracı düzenliyorsunuz.";
        txtPlaka.Text = arac.Plaka;
        txtMarka.Text = arac.Marka;
        txtModel.Text = arac.Model;
        nudYil.Value = Math.Clamp(arac.Yil, (int)nudYil.Minimum, (int)nudYil.Maximum);
        nudUcret.Value = Math.Clamp(arac.GunlukUcret, nudUcret.Minimum, nudUcret.Maximum);
        cmbKategori.SelectedValue = arac.KategoriId;
        cmbDurum.SelectedValue = arac.DurumKodu;
        ResimGoster(arac.Resim);
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            var arac = new Arac
            {
                Id = _seciliId,
                Plaka = txtPlaka.Text,
                Marka = txtMarka.Text,
                Model = txtModel.Text,
                Yil = (int)nudYil.Value,
                GunlukUcret = nudUcret.Value,
                KategoriId = cmbKategori.SelectedValue is int kategoriId ? kategoriId : 0,
                Durum = cmbDurum.SelectedValue is AracDurumu durum ? durum : AracDurumu.Musait,
                Resim = _seciliResim
            };

            _aracService.Kaydet(arac);
            MessageBox.Show("Araç bilgileri kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Temizle();
            Yenile();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Araç kaydedilemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliId == 0)
        {
            MessageBox.Show("Lütfen listeden silinecek aracı seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cevap = MessageBox.Show($"'{txtPlaka.Text}' plakalı aracı silmek istiyor musunuz?",
            "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _aracService.Sil(_seciliId);
            Temizle();
            Yenile();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Araç silinemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => Temizle();

    private void btnResimSec_Click(object? sender, EventArgs e)
    {
        using var secici = new OpenFileDialog
        {
            Title = "Araç Fotoğrafı Seç",
            Filter = ResimYardimcisi.DosyaFiltresi,
            CheckFileExists = true
        };

        if (secici.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            ResimGoster(ResimYardimcisi.Oku(secici.FileName));
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Fotoğraf açılamadı.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnResimKaldir_Click(object? sender, EventArgs e) => ResimGoster(null);

    /// <summary>Seçilen fotoğrafı önizlemede gösterir; <c>null</c> fotoğrafı temizler.</summary>
    private void ResimGoster(byte[]? veri)
    {
        _seciliResim = veri;

        var eski = picFoto.Image;
        picFoto.Image = ResimYardimcisi.Gorsel(veri);
        eski?.Dispose();

        lblResim.Text = veri is null ? "Araç Fotoğrafı" : "Araç Fotoğrafı (seçildi)";
        btnResimKaldir.Enabled = veri is not null;
        lblFotografYok.Visible = veri is null;
    }

    private void Temizle()
    {
        _seciliId = 0;
        btnKaydet.Text = "Kaydet";
        lblFormAlt.Text = "Yeni kayıt ekleyin veya listeden seçin.";
        txtPlaka.Clear();
        txtMarka.Clear();
        txtModel.Clear();
        nudYil.Value = Math.Clamp(DateTime.Today.Year, (int)nudYil.Minimum, (int)nudYil.Maximum);
        nudUcret.Value = 0;
        cmbKategori.SelectedIndex = -1;
        cmbDurum.SelectedValue = AracDurumu.Musait;
        ResimGoster(null);
        dgvAraclar.ClearSelection();
    }

    private static void DurumRengi(DataGridView grid, DataGridViewCellFormattingEventArgs e)
    {
        if (grid.Columns[e.ColumnIndex].DataPropertyName != nameof(AracListeDto.Durum))
        {
            return;
        }

        e.CellStyle!.ForeColor = e.Value?.ToString() switch
        {
            "Müsait" => Tema.Basari,
            "Kirada" => Tema.Uyari,
            "Bakımda" => Tema.Tehlike,
            _ => Tema.Metin
        };
        e.CellStyle.Font = new Font("Segoe UI Semibold", 9f);
    }
}
