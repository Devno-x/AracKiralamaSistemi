namespace AracKiralamaSistemi.Forms.Sayfalar;

partial class KategorilerSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlSol;
    private Label lblFormBaslik;
    private Label lblFormAlt;
    private Label lblAd;
    private TextBox txtAd;
    private Label lblAciklama;
    private TextBox txtAciklama;
    private Button btnKaydet;
    private Button btnTemizle;
    private Button btnSil;
    private Panel pnlSag;
    private Label lblListeBaslik;
    private Label lblSayi;
    private DataGridView dgvKategoriler;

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
        pnlSol = new Panel();
        lblFormBaslik = new Label();
        lblFormAlt = new Label();
        lblAd = new Label();
        txtAd = new TextBox();
        lblAciklama = new Label();
        txtAciklama = new TextBox();
        btnKaydet = new Button();
        btnTemizle = new Button();
        btnSil = new Button();
        pnlSag = new Panel();
        lblListeBaslik = new Label();
        lblSayi = new Label();
        dgvKategoriler = new DataGridView();
        pnlSol.SuspendLayout();
        pnlSag.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKategoriler).BeginInit();
        SuspendLayout();
        // 
        // pnlSol
        // 
        pnlSol.Controls.Add(btnSil);
        pnlSol.Controls.Add(btnTemizle);
        pnlSol.Controls.Add(btnKaydet);
        pnlSol.Controls.Add(txtAciklama);
        pnlSol.Controls.Add(lblAciklama);
        pnlSol.Controls.Add(txtAd);
        pnlSol.Controls.Add(lblAd);
        pnlSol.Controls.Add(lblFormAlt);
        pnlSol.Controls.Add(lblFormBaslik);
        pnlSol.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlSol.Location = new Point(0, 0);
        pnlSol.Name = "pnlSol";
        pnlSol.Size = new Size(330, 716);
        pnlSol.TabIndex = 0;
        // 
        // lblFormBaslik
        // 
        lblFormBaslik.AutoSize = true;
        lblFormBaslik.Location = new Point(22, 18);
        lblFormBaslik.Name = "lblFormBaslik";
        lblFormBaslik.Size = new Size(130, 21);
        lblFormBaslik.TabIndex = 0;
        lblFormBaslik.Text = "Kategori Bilgileri";
        // 
        // lblFormAlt
        // 
        lblFormAlt.AutoSize = true;
        lblFormAlt.Location = new Point(22, 44);
        lblFormAlt.MaximumSize = new Size(286, 0);
        lblFormAlt.Name = "lblFormAlt";
        lblFormAlt.Size = new Size(263, 15);
        lblFormAlt.TabIndex = 1;
        lblFormAlt.Text = "Araç gruplarını buradan yönetebilirsiniz.";
        // 
        // lblAd
        // 
        lblAd.AutoSize = true;
        lblAd.Location = new Point(22, 76);
        lblAd.Name = "lblAd";
        lblAd.Size = new Size(78, 15);
        lblAd.TabIndex = 2;
        lblAd.Text = "Kategori adı";
        // 
        // txtAd
        // 
        txtAd.Location = new Point(22, 95);
        txtAd.MaxLength = 60;
        txtAd.Name = "txtAd";
        txtAd.PlaceholderText = "Örn: SUV";
        txtAd.Size = new Size(286, 25);
        txtAd.TabIndex = 3;
        // 
        // lblAciklama
        // 
        lblAciklama.AutoSize = true;
        lblAciklama.Location = new Point(22, 133);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Size = new Size(61, 15);
        lblAciklama.TabIndex = 4;
        lblAciklama.Text = "Açıklama";
        // 
        // txtAciklama
        // 
        txtAciklama.Location = new Point(22, 152);
        txtAciklama.MaxLength = 250;
        txtAciklama.Multiline = true;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.PlaceholderText = "Kategori hakkında kısa bir açıklama";
        txtAciklama.ScrollBars = ScrollBars.None;
        txtAciklama.Size = new Size(286, 100);
        txtAciklama.TabIndex = 5;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new Point(22, 278);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(137, 42);
        btnKaydet.TabIndex = 6;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.Location = new Point(171, 278);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(137, 42);
        btnTemizle.TabIndex = 7;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new Point(22, 332);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(286, 38);
        btnSil.TabIndex = 8;
        btnSil.Text = "Seçili Kategoriyi Sil";
        btnSil.Click += btnSil_Click;
        // 
        // pnlSag
        // 
        pnlSag.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlSag.Controls.Add(dgvKategoriler);
        pnlSag.Controls.Add(lblSayi);
        pnlSag.Controls.Add(lblListeBaslik);
        pnlSag.Location = new Point(350, 0);
        pnlSag.Name = "pnlSag";
        pnlSag.Size = new Size(682, 716);
        pnlSag.TabIndex = 1;
        // 
        // lblListeBaslik
        // 
        lblListeBaslik.AutoSize = true;
        lblListeBaslik.Location = new Point(22, 18);
        lblListeBaslik.Name = "lblListeBaslik";
        lblListeBaslik.Size = new Size(118, 21);
        lblListeBaslik.TabIndex = 0;
        lblListeBaslik.Text = "Kategori Listesi";
        // 
        // lblSayi
        // 
        lblSayi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSayi.AutoSize = true;
        lblSayi.Location = new Point(590, 56);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(70, 15);
        lblSayi.TabIndex = 1;
        lblSayi.Text = "0 kategori";
        lblSayi.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dgvKategoriler
        // 
        dgvKategoriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKategoriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvKategoriler.Location = new Point(22, 88);
        dgvKategoriler.Name = "dgvKategoriler";
        dgvKategoriler.Size = new Size(638, 606);
        dgvKategoriler.TabIndex = 2;
        // 
        // KategorilerSayfasi
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSag);
        Controls.Add(pnlSol);
        Font = new Font("Segoe UI", 9F);
        Name = "KategorilerSayfasi";
        Size = new Size(1032, 716);
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKategoriler).EndInit();
        ResumeLayout(false);
    }
}
