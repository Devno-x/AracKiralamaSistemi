using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Helpers;
using AracKiralamaSistemi.Models;
using AracKiralamaSistemi.Services;

namespace AracKiralamaSistemi.Forms.Sayfalar;

public partial class KiralamalarSayfasi : UserControl, IYenilenebilir
{
    private sealed record FiltreSecenegi(string Ad, KiralamaDurumu? Deger);

    private readonly KiralamaService _kiralamaService = new();
    private readonly AracService _aracService = new();
    private readonly MusteriService _musteriService = new();
    private bool _yukleniyor;

    public KiralamalarSayfasi()
    {
        InitializeComponent();

        BackColor = Tema.ArkaPlan;
        Tema.Kart(pnlSol);
        Tema.Kart(pnlSag);

        lblFormBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblListeBaslik.Font = new Font("Segoe UI Semibold", 12f);
        lblFormBaslik.ForeColor = Tema.Metin;
        lblListeBaslik.ForeColor = Tema.Metin;

        foreach (var etiket in new[] { lblFormAlt, lblMusteri, lblArac, lblAlis, lblTeslim, lblFiltre })
        {
            etiket.Font = new Font("Segoe UI", 9f);
            etiket.ForeColor = Tema.IkincilMetin;
        }

        lblFormAlt.Font = new Font("Segoe UI", 8.5f);

        Tema.Secim(cmbMusteri);
        Tema.Secim(cmbArac);
        Tema.Secim(cmbFiltre);
        Tema.Tarih(dtpAlis);
        Tema.Tarih(dtpTeslim);

        dtpAlis.MinDate = DateTime.Today;
        dtpTeslim.MinDate = DateTime.Today.AddDays(1);

        pnlOzet.BackColor = Color.FromArgb(248, 250, 252);
        Tema.Yuvarlat(pnlOzet, 10);
        lblOzetBaslik.Font = new Font("Segoe UI Semibold", 8.5f);
        lblOzetBaslik.ForeColor = Tema.IkincilMetin;
        lblOzetGun.Font = new Font("Segoe UI Semibold", 11f);
        lblOzetGun.ForeColor = Tema.Metin;
        lblOzetGunluk.Font = new Font("Segoe UI", 9f);
        lblOzetGunluk.ForeColor = Tema.IkincilMetin;
        lblOzetToplam.Font = new Font("Segoe UI Semibold", 18f);
        lblOzetToplam.ForeColor = Tema.Vurgu;

        Tema.BirincilButon(btnKirala);
        Tema.IkincilButon(btnTeslimAl);

        Tema.Grid(dgvKiralamalar);
        Tema.KolonEkle(dgvKiralamalar, "Araç", "Arac", 20);
        Tema.KolonEkle(dgvKiralamalar, "Müşteri", "Musteri", 16);
        Tema.KolonEkle(dgvKiralamalar, "Alış", "AlisTarihi", 13, "dd.MM.yy");
        Tema.KolonEkle(dgvKiralamalar, "Teslim", "TeslimTarihi", 13, "dd.MM.yy");
        Tema.KolonEkle(dgvKiralamalar, "Tutar", "ToplamTutar", 10, "N0");
        Tema.KolonEkle(dgvKiralamalar, "Durum", "Durum", 14);

        cmbArac.SelectedIndexChanged += (_, _) => OzetGuncelle();
        dtpAlis.ValueChanged += (_, _) =>
        {
            var enErkenTeslim = dtpAlis.Value.Date.AddDays(1);
            dtpTeslim.MinDate = enErkenTeslim;

            if (dtpTeslim.Value.Date < enErkenTeslim)
            {
                dtpTeslim.Value = enErkenTeslim;
            }

            OzetGuncelle();
        };
        dtpTeslim.ValueChanged += (_, _) => OzetGuncelle();
        cmbFiltre.SelectedIndexChanged += (_, _) =>
        {
            if (!_yukleniyor)
            {
                Listele();
            }
        };

        dgvKiralamalar.SelectionChanged += (_, _) =>
        {
            btnTeslimAl.Enabled = dgvKiralamalar.SelectedRows.Count > 0 &&
                dgvKiralamalar.CurrentRow?.DataBoundItem is KiralamaListeDto { Durum: "Aktif" };
        };
        dgvKiralamalar.DataBindingComplete += (_, _) => dgvKiralamalar.ClearSelection();
        dgvKiralamalar.CellFormatting += (_, e) => DurumRengi(dgvKiralamalar, e);

        btnTeslimAl.Enabled = false;
    }

    public void Yenile()
    {
        _yukleniyor = true;

        try
        {
            dtpAlis.MinDate = DateTime.Today;

            if (dtpAlis.Value.Date < DateTime.Today)
            {
                dtpAlis.Value = DateTime.Today;
            }

            dtpTeslim.MinDate = dtpAlis.Value.Date.AddDays(1);

            if (dtpTeslim.Value.Date < dtpTeslim.MinDate)
            {
                dtpTeslim.Value = dtpTeslim.MinDate;
            }

            cmbMusteri.DataSource = _musteriService.Musteriler();
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "Id";
            cmbMusteri.SelectedIndex = cmbMusteri.Items.Count > 0 ? 0 : -1;

            cmbArac.DataSource = _aracService.MusaitAraclar();
            cmbArac.DisplayMember = "Etiket";
            cmbArac.ValueMember = "Id";
            cmbArac.SelectedIndex = cmbArac.Items.Count > 0 ? 0 : -1;

            Tema.BirincilButonDurumu(btnKirala, cmbArac.Items.Count > 0 && cmbMusteri.Items.Count > 0);

            if (cmbFiltre.Items.Count == 0)
            {
                cmbFiltre.DataSource = new List<FiltreSecenegi>
                {
                    new("Tümü", null),
                    new("Aktif", KiralamaDurumu.Aktif),
                    new("Tamamlandı", KiralamaDurumu.Tamamlandi)
                };
                cmbFiltre.DisplayMember = "Ad";
                cmbFiltre.SelectedIndex = 0;
            }
        }
        finally
        {
            _yukleniyor = false;
        }

        OzetGuncelle();
        Listele();
    }

    private void Listele()
    {
        try
        {
            var filtre = (cmbFiltre.SelectedItem as FiltreSecenegi)?.Deger;
            var liste = _kiralamaService.Listele(filtre);
            dgvKiralamalar.DataSource = liste;
            dgvKiralamalar.ClearSelection();
            btnTeslimAl.Enabled = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kiralama listesi yüklenemedi.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OzetGuncelle()
    {
        var arac = cmbArac.SelectedItem as AracSecenegi;
        var gun = Kiralama.GunHesapla(dtpAlis.Value, dtpTeslim.Value);

        lblOzetGun.Text = $"{gun} gün";
        lblOzetGunluk.Text = arac is not null
            ? $"Günlük {arac.GunlukUcret:N0} ₺"
            : cmbArac.Items.Count == 0 ? "Müsait araç yok" : "Araç seçilmedi";
        lblOzetToplam.Text = arac is null ? "-" : $"{gun * arac.GunlukUcret:N0} ₺";
    }

    private void btnKirala_Click(object? sender, EventArgs e)
    {
        try
        {
            var aracId = cmbArac.SelectedValue is int secilenArac ? secilenArac : 0;
            var musteriId = cmbMusteri.SelectedValue is int secilenMusteri ? secilenMusteri : 0;

            _kiralamaService.Kirala(aracId, musteriId, dtpAlis.Value, dtpTeslim.Value);

            MessageBox.Show("Kiralama kaydı oluşturuldu. Araç kirada olarak işaretlendi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Yenile();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kiralama oluşturulamadı.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTeslimAl_Click(object? sender, EventArgs e)
    {
        if (dgvKiralamalar.CurrentRow?.DataBoundItem is not KiralamaListeDto kiralama)
        {
            MessageBox.Show("Lütfen listeden bir kiralama seçin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cevap = MessageBox.Show(
            $"{kiralama.Arac} aracını {kiralama.Musteri} müşterisinden teslim almak istiyor musunuz?",
            "Teslim Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (cevap != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _kiralamaService.TeslimAl(kiralama.Id);
            MessageBox.Show("Araç teslim alındı ve yeniden müsait duruma geçti.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Yenile();
        }
        catch (IsKuraliException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Teslim işlemi tamamlanamadı.\n\n" + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void DurumRengi(DataGridView grid, DataGridViewCellFormattingEventArgs e)
    {
        if (grid.Columns[e.ColumnIndex].DataPropertyName != nameof(KiralamaListeDto.Durum))
        {
            return;
        }

        e.CellStyle!.ForeColor = e.Value?.ToString() switch
        {
            "Aktif" => Tema.Vurgu,
            "Tamamlandı" => Tema.Basari,
            "İptal" => Tema.Tehlike,
            _ => Tema.Metin
        };
        e.CellStyle.Font = new Font("Segoe UI Semibold", 9f);
    }
}
