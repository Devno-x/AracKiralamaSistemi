using System.Globalization;
using AracKiralamaSistemi.Forms.Sayfalar;
using AracKiralamaSistemi.Helpers;

namespace AracKiralamaSistemi.Forms;

public partial class AnaForm : Form
{
    private readonly Dictionary<Button, UserControl> _sayfalar = new();
    private Button? _aktifButon;

    public AnaForm()
    {
        InitializeComponent();

        BackColor = Tema.ArkaPlan;
        pnlIcerik.BackColor = Tema.ArkaPlan;
        pnlYan.BackColor = Tema.Sidebar;
        pnlUst.BackColor = Tema.Yuzey;
        pnlGosterge.BackColor = Tema.Vurgu;

        lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd", new CultureInfo("tr-TR"));
        lblTarih.ForeColor = Tema.IkincilMetin;

        NavStillendir(btnPanel);
        NavStillendir(btnAraclar);
        NavStillendir(btnMusteriler);
        NavStillendir(btnKiralamalar);
        NavStillendir(btnKategoriler);

        Resize += (_, _) => TarihiYerles();
        TarihiYerles();

        SayfaAc(btnPanel, () => new PanelSayfasi());
    }

    private void NavStillendir(Button buton)
    {
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;
        buton.BackColor = Tema.Sidebar;
        buton.ForeColor = Color.FromArgb(203, 213, 225);
        buton.Font = new Font("Segoe UI", 10f);
        buton.TextAlign = ContentAlignment.MiddleLeft;
        buton.Padding = new Padding(24, 0, 0, 0);
        buton.Cursor = Cursors.Hand;
        buton.UseVisualStyleBackColor = false;

        buton.MouseEnter += (_, _) =>
        {
            if (buton != _aktifButon)
            {
                buton.BackColor = Tema.SidebarHover;
                buton.ForeColor = Color.White;
            }
        };

        buton.MouseLeave += (_, _) =>
        {
            if (buton != _aktifButon)
            {
                buton.BackColor = Tema.Sidebar;
                buton.ForeColor = Color.FromArgb(203, 213, 225);
            }
        };
    }

    private void SayfaAc(Button buton, Func<UserControl> olustur)
    {
        if (!_sayfalar.TryGetValue(buton, out var sayfa))
        {
            sayfa = olustur();
            sayfa.Dock = DockStyle.Fill;
            _sayfalar[buton] = sayfa;
        }

        pnlIcerik.SuspendLayout();
        pnlIcerik.Controls.Clear();
        pnlIcerik.Controls.Add(sayfa);
        pnlIcerik.ResumeLayout();

        lblSayfaBaslik.Text = buton.Text.Trim();

        if (sayfa is IYenilenebilir yenilenebilir)
        {
            yenilenebilir.Yenile();
        }

        AktifButonuAyarla(buton);
    }

    private void AktifButonuAyarla(Button buton)
    {
        foreach (var aday in new[] { btnPanel, btnAraclar, btnMusteriler, btnKiralamalar, btnKategoriler })
        {
            aday.BackColor = Tema.Sidebar;
            aday.ForeColor = Color.FromArgb(203, 213, 225);
        }

        _aktifButon = buton;
        buton.BackColor = Tema.SidebarHover;
        buton.ForeColor = Color.White;

        pnlGosterge.Top = buton.Top + (buton.Height - pnlGosterge.Height) / 2;
        pnlGosterge.BringToFront();
    }

    private void TarihiYerles()
    {
        lblTarih.Left = Math.Max(0, pnlUst.ClientSize.Width - lblTarih.Width - 28);
    }

    private void btnPanel_Click(object? sender, EventArgs e) => SayfaAc(btnPanel, () => new PanelSayfasi());

    private void btnAraclar_Click(object? sender, EventArgs e) => SayfaAc(btnAraclar, () => new AraclarSayfasi());

    private void btnMusteriler_Click(object? sender, EventArgs e) => SayfaAc(btnMusteriler, () => new MusterilerSayfasi());

    private void btnKiralamalar_Click(object? sender, EventArgs e) => SayfaAc(btnKiralamalar, () => new KiralamalarSayfasi());

    private void btnKategoriler_Click(object? sender, EventArgs e) => SayfaAc(btnKategoriler, () => new KategorilerSayfasi());

    private void pnlUst_Paint(object? sender, PaintEventArgs e)
    {
        using var kalem = new Pen(Tema.Kenar);
        e.Graphics.DrawLine(kalem, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
    }
}
