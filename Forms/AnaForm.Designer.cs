namespace AracKiralamaSistemi.Forms;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlYan;
    private Panel pnlLogo;
    private Label lblLogo;
    private Label lblLogoAlt;
    private Button btnPanel;
    private Button btnAraclar;
    private Button btnMusteriler;
    private Button btnKiralamalar;
    private Button btnKategoriler;
    private Panel pnlGosterge;
    private Label lblAltBilgi;
    private Panel pnlUst;
    private Label lblSayfaBaslik;
    private Label lblTarih;
    private Panel pnlIcerik;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlYan = new Panel();
        pnlLogo = new Panel();
        lblLogo = new Label();
        lblLogoAlt = new Label();
        btnPanel = new Button();
        btnAraclar = new Button();
        btnMusteriler = new Button();
        btnKiralamalar = new Button();
        btnKategoriler = new Button();
        pnlGosterge = new Panel();
        lblAltBilgi = new Label();
        pnlUst = new Panel();
        lblSayfaBaslik = new Label();
        lblTarih = new Label();
        pnlIcerik = new Panel();
        pnlYan.SuspendLayout();
        pnlLogo.SuspendLayout();
        pnlUst.SuspendLayout();
        SuspendLayout();
        // 
        // pnlYan
        // 
        pnlYan.Controls.Add(pnlGosterge);
        pnlYan.Controls.Add(btnKategoriler);
        pnlYan.Controls.Add(btnKiralamalar);
        pnlYan.Controls.Add(btnMusteriler);
        pnlYan.Controls.Add(btnAraclar);
        pnlYan.Controls.Add(btnPanel);
        pnlYan.Controls.Add(lblAltBilgi);
        pnlYan.Controls.Add(pnlLogo);
        pnlYan.Dock = DockStyle.Left;
        pnlYan.Location = new Point(0, 0);
        pnlYan.Name = "pnlYan";
        pnlYan.Size = new Size(240, 840);
        pnlYan.TabIndex = 0;
        // 
        // pnlLogo
        // 
        pnlLogo.Controls.Add(lblLogoAlt);
        pnlLogo.Controls.Add(lblLogo);
        pnlLogo.Dock = DockStyle.Top;
        pnlLogo.Location = new Point(0, 0);
        pnlLogo.Name = "pnlLogo";
        pnlLogo.Size = new Size(240, 108);
        pnlLogo.TabIndex = 0;
        // 
        // lblLogo
        // 
        lblLogo.AutoSize = true;
        lblLogo.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(24, 30);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(126, 32);
        lblLogo.TabIndex = 0;
        lblLogo.Text = "AutoRent";
        // 
        // lblLogoAlt
        // 
        lblLogoAlt.AutoSize = true;
        lblLogoAlt.Font = new Font("Segoe UI", 8.5F);
        lblLogoAlt.ForeColor = Color.FromArgb(148, 163, 184);
        lblLogoAlt.Location = new Point(26, 64);
        lblLogoAlt.Name = "lblLogoAlt";
        lblLogoAlt.Size = new Size(122, 15);
        lblLogoAlt.TabIndex = 1;
        lblLogoAlt.Text = "Araç Kiralama Yönetimi";
        // 
        // btnPanel
        // 
        btnPanel.Location = new Point(0, 128);
        btnPanel.Name = "btnPanel";
        btnPanel.Size = new Size(240, 48);
        btnPanel.TabIndex = 1;
        btnPanel.Text = "   Genel Bakış";
        btnPanel.Click += btnPanel_Click;
        // 
        // btnAraclar
        // 
        btnAraclar.Location = new Point(0, 184);
        btnAraclar.Name = "btnAraclar";
        btnAraclar.Size = new Size(240, 48);
        btnAraclar.TabIndex = 2;
        btnAraclar.Text = "   Araçlar";
        btnAraclar.Click += btnAraclar_Click;
        // 
        // btnMusteriler
        // 
        btnMusteriler.Location = new Point(0, 240);
        btnMusteriler.Name = "btnMusteriler";
        btnMusteriler.Size = new Size(240, 48);
        btnMusteriler.TabIndex = 3;
        btnMusteriler.Text = "   Müşteriler";
        btnMusteriler.Click += btnMusteriler_Click;
        // 
        // btnKiralamalar
        // 
        btnKiralamalar.Location = new Point(0, 296);
        btnKiralamalar.Name = "btnKiralamalar";
        btnKiralamalar.Size = new Size(240, 48);
        btnKiralamalar.TabIndex = 4;
        btnKiralamalar.Text = "   Kiralamalar";
        btnKiralamalar.Click += btnKiralamalar_Click;
        // 
        // btnKategoriler
        // 
        btnKategoriler.Location = new Point(0, 352);
        btnKategoriler.Name = "btnKategoriler";
        btnKategoriler.Size = new Size(240, 48);
        btnKategoriler.TabIndex = 5;
        btnKategoriler.Text = "   Kategoriler";
        btnKategoriler.Click += btnKategoriler_Click;
        // 
        // pnlGosterge
        // 
        pnlGosterge.BackColor = Color.FromArgb(37, 99, 235);
        pnlGosterge.Location = new Point(0, 141);
        pnlGosterge.Name = "pnlGosterge";
        pnlGosterge.Size = new Size(4, 22);
        pnlGosterge.TabIndex = 6;
        // 
        // lblAltBilgi
        // 
        lblAltBilgi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblAltBilgi.AutoSize = true;
        lblAltBilgi.Font = new Font("Segoe UI", 8.5F);
        lblAltBilgi.ForeColor = Color.FromArgb(148, 163, 184);
        lblAltBilgi.Location = new Point(24, 758);
        lblAltBilgi.MaximumSize = new Size(196, 0);
        lblAltBilgi.Name = "lblAltBilgi";
        lblAltBilgi.Size = new Size(120, 65);
        lblAltBilgi.TabIndex = 7;
        lblAltBilgi.Text = "BYP219 • Final Projesi\r\nAbdulsamet Atılgan\r\nMehmet Akif\r\nİbrahim Kalafat";
        // 
        // pnlUst
        // 
        pnlUst.Controls.Add(lblTarih);
        pnlUst.Controls.Add(lblSayfaBaslik);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Location = new Point(240, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1080, 76);
        pnlUst.TabIndex = 1;
        pnlUst.Paint += pnlUst_Paint;
        // 
        // lblSayfaBaslik
        // 
        lblSayfaBaslik.AutoSize = true;
        lblSayfaBaslik.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        lblSayfaBaslik.ForeColor = Color.FromArgb(15, 23, 42);
        lblSayfaBaslik.Location = new Point(28, 22);
        lblSayfaBaslik.Name = "lblSayfaBaslik";
        lblSayfaBaslik.Size = new Size(120, 30);
        lblSayfaBaslik.TabIndex = 0;
        lblSayfaBaslik.Text = "Genel Bakış";
        // 
        // lblTarih
        // 
        lblTarih.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTarih.AutoSize = true;
        lblTarih.Font = new Font("Segoe UI", 9.5F);
        lblTarih.ForeColor = Color.FromArgb(100, 116, 139);
        lblTarih.Location = new Point(860, 30);
        lblTarih.Name = "lblTarih";
        lblTarih.Size = new Size(100, 17);
        lblTarih.TabIndex = 1;
        lblTarih.Text = "12 Aralık 2026";
        // 
        // pnlIcerik
        // 
        pnlIcerik.Dock = DockStyle.Fill;
        pnlIcerik.Location = new Point(240, 76);
        pnlIcerik.Name = "pnlIcerik";
        pnlIcerik.Padding = new Padding(24);
        pnlIcerik.Size = new Size(1080, 764);
        pnlIcerik.TabIndex = 2;
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(241, 245, 249);
        ClientSize = new Size(1320, 840);
        Controls.Add(pnlIcerik);
        Controls.Add(pnlUst);
        Controls.Add(pnlYan);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1200, 760);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "AutoRent • Araç Kiralama Sistemi";
        pnlYan.ResumeLayout(false);
        pnlYan.PerformLayout();
        pnlLogo.ResumeLayout(false);
        pnlLogo.PerformLayout();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ResumeLayout(false);
    }
}
