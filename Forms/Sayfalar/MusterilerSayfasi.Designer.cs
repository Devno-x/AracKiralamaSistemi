namespace AracKiralamaSistemi.Forms.Sayfalar;

partial class MusterilerSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlSol;
    private Label lblFormBaslik;
    private Label lblFormAlt;
    private Label lblAdSoyad;
    private TextBox txtAdSoyad;
    private Label lblTcNo;
    private TextBox txtTcNo;
    private Label lblTelefon;
    private TextBox txtTelefon;
    private Label lblEhliyet;
    private TextBox txtEhliyet;
    private Button btnKaydet;
    private Button btnTemizle;
    private Button btnSil;
    private Panel pnlSag;
    private Label lblListeBaslik;
    private Label lblArama;
    private TextBox txtArama;
    private Label lblSayi;
    private DataGridView dgvMusteriler;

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
        lblAdSoyad = new Label();
        txtAdSoyad = new TextBox();
        lblTcNo = new Label();
        txtTcNo = new TextBox();
        lblTelefon = new Label();
        txtTelefon = new TextBox();
        lblEhliyet = new Label();
        txtEhliyet = new TextBox();
        btnKaydet = new Button();
        btnTemizle = new Button();
        btnSil = new Button();
        pnlSag = new Panel();
        lblListeBaslik = new Label();
        lblArama = new Label();
        txtArama = new TextBox();
        lblSayi = new Label();
        dgvMusteriler = new DataGridView();
        pnlSol.SuspendLayout();
        pnlSag.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
        SuspendLayout();
        // 
        // pnlSol
        // 
        pnlSol.Controls.Add(btnSil);
        pnlSol.Controls.Add(btnTemizle);
        pnlSol.Controls.Add(btnKaydet);
        pnlSol.Controls.Add(txtEhliyet);
        pnlSol.Controls.Add(lblEhliyet);
        pnlSol.Controls.Add(txtTelefon);
        pnlSol.Controls.Add(lblTelefon);
        pnlSol.Controls.Add(txtTcNo);
        pnlSol.Controls.Add(lblTcNo);
        pnlSol.Controls.Add(txtAdSoyad);
        pnlSol.Controls.Add(lblAdSoyad);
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
        lblFormBaslik.Size = new Size(143, 21);
        lblFormBaslik.TabIndex = 0;
        lblFormBaslik.Text = "Müşteri Bilgileri";
        // 
        // lblFormAlt
        // 
        lblFormAlt.AutoSize = true;
        lblFormAlt.Location = new Point(22, 44);
        lblFormAlt.MaximumSize = new Size(286, 0);
        lblFormAlt.Name = "lblFormAlt";
        lblFormAlt.Size = new Size(243, 15);
        lblFormAlt.TabIndex = 1;
        lblFormAlt.Text = "Yeni kayıt ekleyin veya listeden seçin.";
        // 
        // lblAdSoyad
        // 
        lblAdSoyad.AutoSize = true;
        lblAdSoyad.Location = new Point(22, 76);
        lblAdSoyad.Name = "lblAdSoyad";
        lblAdSoyad.Size = new Size(60, 15);
        lblAdSoyad.TabIndex = 2;
        lblAdSoyad.Text = "Ad Soyad";
        // 
        // txtAdSoyad
        // 
        txtAdSoyad.Location = new Point(22, 95);
        txtAdSoyad.MaxLength = 100;
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.PlaceholderText = "Örn: Ayşe Yılmaz";
        txtAdSoyad.Size = new Size(286, 25);
        txtAdSoyad.TabIndex = 3;
        // 
        // lblTcNo
        // 
        lblTcNo.AutoSize = true;
        lblTcNo.Location = new Point(22, 133);
        lblTcNo.Name = "lblTcNo";
        lblTcNo.Size = new Size(76, 15);
        lblTcNo.TabIndex = 4;
        lblTcNo.Text = "T.C. Kimlik No";
        // 
        // txtTcNo
        // 
        txtTcNo.Location = new Point(22, 152);
        txtTcNo.MaxLength = 11;
        txtTcNo.Name = "txtTcNo";
        txtTcNo.PlaceholderText = "11 haneli kimlik numarası";
        txtTcNo.Size = new Size(286, 25);
        txtTcNo.TabIndex = 5;
        // 
        // lblTelefon
        // 
        lblTelefon.AutoSize = true;
        lblTelefon.Location = new Point(22, 190);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Size = new Size(47, 15);
        lblTelefon.TabIndex = 6;
        lblTelefon.Text = "Telefon";
        // 
        // txtTelefon
        // 
        txtTelefon.Location = new Point(22, 209);
        txtTelefon.MaxLength = 20;
        txtTelefon.Name = "txtTelefon";
        txtTelefon.PlaceholderText = "05xx xxx xx xx";
        txtTelefon.Size = new Size(286, 25);
        txtTelefon.TabIndex = 7;
        // 
        // lblEhliyet
        // 
        lblEhliyet.AutoSize = true;
        lblEhliyet.Location = new Point(22, 247);
        lblEhliyet.Name = "lblEhliyet";
        lblEhliyet.Size = new Size(79, 15);
        lblEhliyet.TabIndex = 8;
        lblEhliyet.Text = "Ehliyet No";
        // 
        // txtEhliyet
        // 
        txtEhliyet.Location = new Point(22, 266);
        txtEhliyet.MaxLength = 20;
        txtEhliyet.Name = "txtEhliyet";
        txtEhliyet.PlaceholderText = "Örn: B123456";
        txtEhliyet.Size = new Size(286, 25);
        txtEhliyet.TabIndex = 9;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new Point(22, 318);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(137, 42);
        btnKaydet.TabIndex = 10;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.Location = new Point(171, 318);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(137, 42);
        btnTemizle.TabIndex = 11;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new Point(22, 372);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(286, 38);
        btnSil.TabIndex = 12;
        btnSil.Text = "Seçili Müşteriyi Sil";
        btnSil.Click += btnSil_Click;
        // 
        // pnlSag
        // 
        pnlSag.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlSag.Controls.Add(dgvMusteriler);
        pnlSag.Controls.Add(lblSayi);
        pnlSag.Controls.Add(txtArama);
        pnlSag.Controls.Add(lblArama);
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
        lblListeBaslik.Size = new Size(110, 21);
        lblListeBaslik.TabIndex = 0;
        lblListeBaslik.Text = "Müşteri Listesi";
        // 
        // lblArama
        // 
        lblArama.AutoSize = true;
        lblArama.Location = new Point(22, 56);
        lblArama.Name = "lblArama";
        lblArama.Size = new Size(27, 15);
        lblArama.TabIndex = 1;
        lblArama.Text = "Ara";
        // 
        // txtArama
        // 
        txtArama.Location = new Point(55, 48);
        txtArama.Name = "txtArama";
        txtArama.PlaceholderText = "Ad, T.C. kimlik veya telefon ara...";
        txtArama.Size = new Size(320, 25);
        txtArama.TabIndex = 2;
        // 
        // lblSayi
        // 
        lblSayi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSayi.AutoSize = true;
        lblSayi.Location = new Point(590, 56);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(70, 15);
        lblSayi.TabIndex = 3;
        lblSayi.Text = "0 müşteri";
        lblSayi.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dgvMusteriler
        // 
        dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvMusteriler.Location = new Point(22, 88);
        dgvMusteriler.Name = "dgvMusteriler";
        dgvMusteriler.Size = new Size(638, 606);
        dgvMusteriler.TabIndex = 4;
        // 
        // MusterilerSayfasi
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSag);
        Controls.Add(pnlSol);
        Font = new Font("Segoe UI", 9F);
        Name = "MusterilerSayfasi";
        Size = new Size(1032, 716);
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
        ResumeLayout(false);
    }
}
