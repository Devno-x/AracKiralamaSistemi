namespace AracKiralamaSistemi.Forms.Sayfalar;

partial class AraclarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlSol;
    private Label lblFormBaslik;
    private Label lblFormAlt;
    private Label lblPlaka;
    private TextBox txtPlaka;
    private Label lblMarka;
    private TextBox txtMarka;
    private Label lblModel;
    private TextBox txtModel;
    private Label lblYil;
    private NumericUpDown nudYil;
    private Label lblUcret;
    private NumericUpDown nudUcret;
    private Label lblKategori;
    private ComboBox cmbKategori;
    private Label lblDurum;
    private ComboBox cmbDurum;
    private Label lblResim;
    private PictureBox picFoto;
    private Label lblFotografYok;
    private Button btnResimSec;
    private Button btnResimKaldir;
    private Button btnKaydet;
    private Button btnTemizle;
    private Button btnSil;
    private Panel pnlSag;
    private Label lblListeBaslik;
    private Label lblArama;
    private TextBox txtArama;
    private Label lblSayi;
    private DataGridView dgvAraclar;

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
        lblPlaka = new Label();
        txtPlaka = new TextBox();
        lblMarka = new Label();
        txtMarka = new TextBox();
        lblModel = new Label();
        txtModel = new TextBox();
        lblYil = new Label();
        nudYil = new NumericUpDown();
        lblUcret = new Label();
        nudUcret = new NumericUpDown();
        lblKategori = new Label();
        cmbKategori = new ComboBox();
        lblDurum = new Label();
        cmbDurum = new ComboBox();
        lblResim = new Label();
        picFoto = new PictureBox();
        lblFotografYok = new Label();
        btnResimSec = new Button();
        btnResimKaldir = new Button();
        btnKaydet = new Button();
        btnTemizle = new Button();
        btnSil = new Button();
        pnlSag = new Panel();
        lblListeBaslik = new Label();
        lblArama = new Label();
        txtArama = new TextBox();
        lblSayi = new Label();
        dgvAraclar = new DataGridView();
        pnlSol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudYil).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
        pnlSag.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAraclar).BeginInit();
        SuspendLayout();
        // 
        // pnlSol
        // 
        pnlSol.Controls.Add(btnSil);
        pnlSol.Controls.Add(btnTemizle);
        pnlSol.Controls.Add(btnKaydet);
        pnlSol.Controls.Add(btnResimKaldir);
        pnlSol.Controls.Add(btnResimSec);
        pnlSol.Controls.Add(picFoto);
        pnlSol.Controls.Add(lblResim);
        pnlSol.Controls.Add(cmbDurum);
        pnlSol.Controls.Add(lblDurum);
        pnlSol.Controls.Add(cmbKategori);
        pnlSol.Controls.Add(lblKategori);
        pnlSol.Controls.Add(nudUcret);
        pnlSol.Controls.Add(lblUcret);
        pnlSol.Controls.Add(nudYil);
        pnlSol.Controls.Add(lblYil);
        pnlSol.Controls.Add(txtModel);
        pnlSol.Controls.Add(lblModel);
        pnlSol.Controls.Add(txtMarka);
        pnlSol.Controls.Add(lblMarka);
        pnlSol.Controls.Add(txtPlaka);
        pnlSol.Controls.Add(lblPlaka);
        pnlSol.Controls.Add(lblFormAlt);
        pnlSol.Controls.Add(lblFormBaslik);
        pnlSol.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlSol.AutoScroll = true;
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
        lblFormBaslik.Size = new Size(117, 21);
        lblFormBaslik.TabIndex = 0;
        lblFormBaslik.Text = "Araç Bilgileri";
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
        // lblPlaka
        // 
        lblPlaka.AutoSize = true;
        lblPlaka.Location = new Point(22, 76);
        lblPlaka.Name = "lblPlaka";
        lblPlaka.Size = new Size(38, 15);
        lblPlaka.TabIndex = 2;
        lblPlaka.Text = "Plaka";
        // 
        // txtPlaka
        // 
        txtPlaka.Location = new Point(22, 95);
        txtPlaka.MaxLength = 15;
        txtPlaka.Name = "txtPlaka";
        txtPlaka.PlaceholderText = "Örn: 34 ABC 123";
        txtPlaka.Size = new Size(286, 25);
        txtPlaka.TabIndex = 3;
        // 
        // lblMarka
        // 
        lblMarka.AutoSize = true;
        lblMarka.Location = new Point(22, 133);
        lblMarka.Name = "lblMarka";
        lblMarka.Size = new Size(43, 15);
        lblMarka.TabIndex = 4;
        lblMarka.Text = "Marka";
        // 
        // txtMarka
        // 
        txtMarka.Location = new Point(22, 152);
        txtMarka.MaxLength = 60;
        txtMarka.Name = "txtMarka";
        txtMarka.PlaceholderText = "Örn: Renault";
        txtMarka.Size = new Size(286, 25);
        txtMarka.TabIndex = 5;
        // 
        // lblModel
        // 
        lblModel.AutoSize = true;
        lblModel.Location = new Point(22, 190);
        lblModel.Name = "lblModel";
        lblModel.Size = new Size(45, 15);
        lblModel.TabIndex = 6;
        lblModel.Text = "Model";
        // 
        // txtModel
        // 
        txtModel.Location = new Point(22, 209);
        txtModel.MaxLength = 60;
        txtModel.Name = "txtModel";
        txtModel.PlaceholderText = "Örn: Clio";
        txtModel.Size = new Size(286, 25);
        txtModel.TabIndex = 7;
        // 
        // lblYil
        // 
        lblYil.AutoSize = true;
        lblYil.Location = new Point(22, 247);
        lblYil.Name = "lblYil";
        lblYil.Size = new Size(25, 15);
        lblYil.TabIndex = 8;
        lblYil.Text = "Yıl";
        // 
        // nudYil
        // 
        nudYil.Location = new Point(22, 266);
        nudYil.Maximum = new decimal(new int[] { 2035, 0, 0, 0 });
        nudYil.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
        nudYil.Name = "nudYil";
        nudYil.Size = new Size(130, 25);
        nudYil.TabIndex = 9;
        nudYil.Value = new decimal(new int[] { 2024, 0, 0, 0 });
        // 
        // lblUcret
        // 
        lblUcret.AutoSize = true;
        lblUcret.Location = new Point(168, 247);
        lblUcret.Name = "lblUcret";
        lblUcret.Size = new Size(86, 15);
        lblUcret.TabIndex = 10;
        lblUcret.Text = "Günlük ücret";
        // 
        // nudUcret
        // 
        nudUcret.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        nudUcret.Location = new Point(168, 266);
        nudUcret.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        nudUcret.Name = "nudUcret";
        nudUcret.Size = new Size(140, 25);
        nudUcret.TabIndex = 11;
        nudUcret.ThousandsSeparator = true;
        // 
        // lblKategori
        // 
        lblKategori.AutoSize = true;
        lblKategori.Location = new Point(22, 304);
        lblKategori.Name = "lblKategori";
        lblKategori.Size = new Size(55, 15);
        lblKategori.TabIndex = 12;
        lblKategori.Text = "Kategori";
        // 
        // cmbKategori
        // 
        cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKategori.FormattingEnabled = true;
        cmbKategori.Location = new Point(22, 323);
        cmbKategori.Name = "cmbKategori";
        cmbKategori.Size = new Size(286, 25);
        cmbKategori.TabIndex = 13;
        // 
        // lblDurum
        // 
        lblDurum.AutoSize = true;
        lblDurum.Location = new Point(22, 361);
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(47, 15);
        lblDurum.TabIndex = 14;
        lblDurum.Text = "Durum";
        // 
        // cmbDurum
        // 
        cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDurum.FormattingEnabled = true;
        cmbDurum.Location = new Point(22, 380);
        cmbDurum.Name = "cmbDurum";
        cmbDurum.Size = new Size(286, 25);
        cmbDurum.TabIndex = 15;
        // 
        // lblResim
        // 
        lblResim.AutoSize = true;
        lblResim.Location = new Point(22, 424);
        lblResim.Name = "lblResim";
        lblResim.Size = new Size(97, 15);
        lblResim.TabIndex = 16;
        lblResim.Text = "Araç Fotoğrafı";
        // 
        // picFoto
        // 
        picFoto.BackColor = Color.FromArgb(248, 250, 252);
        picFoto.BorderStyle = BorderStyle.FixedSingle;
        picFoto.Controls.Add(lblFotografYok);
        picFoto.Location = new Point(22, 443);
        picFoto.Name = "picFoto";
        picFoto.Size = new Size(286, 104);
        picFoto.SizeMode = PictureBoxSizeMode.Zoom;
        picFoto.TabIndex = 17;
        picFoto.TabStop = false;
        // 
        // lblFotografYok
        // 
        lblFotografYok.BackColor = Color.Transparent;
        lblFotografYok.Dock = DockStyle.Fill;
        lblFotografYok.Font = new Font("Segoe UI", 9F);
        lblFotografYok.ForeColor = Color.FromArgb(148, 163, 184);
        lblFotografYok.Location = new Point(0, 0);
        lblFotografYok.Name = "lblFotografYok";
        lblFotografYok.Size = new Size(284, 102);
        lblFotografYok.TabIndex = 0;
        lblFotografYok.Text = "Fotoğraf seçilmedi";
        lblFotografYok.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnResimSec
        // 
        btnResimSec.Location = new Point(22, 553);
        btnResimSec.Name = "btnResimSec";
        btnResimSec.Size = new Size(137, 32);
        btnResimSec.TabIndex = 18;
        btnResimSec.Text = "Fotoğraf Seç";
        btnResimSec.Click += btnResimSec_Click;
        // 
        // btnResimKaldir
        // 
        btnResimKaldir.Location = new Point(171, 553);
        btnResimKaldir.Name = "btnResimKaldir";
        btnResimKaldir.Size = new Size(137, 32);
        btnResimKaldir.TabIndex = 19;
        btnResimKaldir.Text = "Fotoğrafı Kaldır";
        btnResimKaldir.Click += btnResimKaldir_Click;
        // 
        // btnKaydet
        // 
        btnKaydet.Location = new Point(22, 597);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(137, 42);
        btnKaydet.TabIndex = 20;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.Location = new Point(171, 597);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(137, 42);
        btnTemizle.TabIndex = 21;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new Point(22, 649);
        btnSil.Name = "btnSil";
        btnSil.Size = new Size(286, 38);
        btnSil.TabIndex = 22;
        btnSil.Text = "Seçili Aracı Sil";
        btnSil.Click += btnSil_Click;
        // 
        // pnlSag
        // 
        pnlSag.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlSag.Controls.Add(dgvAraclar);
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
        lblListeBaslik.Size = new Size(89, 21);
        lblListeBaslik.TabIndex = 0;
        lblListeBaslik.Text = "Araç Listesi";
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
        txtArama.PlaceholderText = "Plaka, marka veya model ara...";
        txtArama.Size = new Size(320, 25);
        txtArama.TabIndex = 2;
        // 
        // lblSayi
        // 
        lblSayi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSayi.AutoSize = true;
        lblSayi.Location = new Point(612, 56);
        lblSayi.Name = "lblSayi";
        lblSayi.Size = new Size(48, 15);
        lblSayi.TabIndex = 3;
        lblSayi.Text = "0 araç";
        lblSayi.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dgvAraclar
        // 
        dgvAraclar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAraclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvAraclar.Location = new Point(22, 88);
        dgvAraclar.Name = "dgvAraclar";
        dgvAraclar.Size = new Size(638, 606);
        dgvAraclar.TabIndex = 4;
        // 
        // AraclarSayfasi
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSag);
        Controls.Add(pnlSol);
        Font = new Font("Segoe UI", 9F);
        Name = "AraclarSayfasi";
        Size = new Size(1032, 716);
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudYil).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAraclar).EndInit();
        ResumeLayout(false);
    }
}
