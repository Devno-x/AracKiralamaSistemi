namespace AracKiralamaSistemi.Forms.Sayfalar;

partial class KiralamalarSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlSol;
    private Label lblFormBaslik;
    private Label lblFormAlt;
    private Label lblMusteri;
    private ComboBox cmbMusteri;
    private Label lblArac;
    private ComboBox cmbArac;
    private Label lblAlis;
    private DateTimePicker dtpAlis;
    private Label lblTeslim;
    private DateTimePicker dtpTeslim;
    private Panel pnlOzet;
    private Label lblOzetBaslik;
    private Label lblOzetGun;
    private Label lblOzetGunluk;
    private Label lblOzetToplam;
    private Button btnKirala;
    private Panel pnlSag;
    private Label lblListeBaslik;
    private Label lblFiltre;
    private ComboBox cmbFiltre;
    private Button btnTeslimAl;
    private DataGridView dgvKiralamalar;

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
        lblMusteri = new Label();
        cmbMusteri = new ComboBox();
        lblArac = new Label();
        cmbArac = new ComboBox();
        lblAlis = new Label();
        dtpAlis = new DateTimePicker();
        lblTeslim = new Label();
        dtpTeslim = new DateTimePicker();
        pnlOzet = new Panel();
        lblOzetBaslik = new Label();
        lblOzetGun = new Label();
        lblOzetGunluk = new Label();
        lblOzetToplam = new Label();
        btnKirala = new Button();
        pnlSag = new Panel();
        lblListeBaslik = new Label();
        lblFiltre = new Label();
        cmbFiltre = new ComboBox();
        btnTeslimAl = new Button();
        dgvKiralamalar = new DataGridView();
        pnlSol.SuspendLayout();
        pnlOzet.SuspendLayout();
        pnlSag.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).BeginInit();
        SuspendLayout();
        // 
        // pnlSol
        // 
        pnlSol.Controls.Add(btnKirala);
        pnlSol.Controls.Add(pnlOzet);
        pnlSol.Controls.Add(dtpTeslim);
        pnlSol.Controls.Add(lblTeslim);
        pnlSol.Controls.Add(dtpAlis);
        pnlSol.Controls.Add(lblAlis);
        pnlSol.Controls.Add(cmbArac);
        pnlSol.Controls.Add(lblArac);
        pnlSol.Controls.Add(cmbMusteri);
        pnlSol.Controls.Add(lblMusteri);
        pnlSol.Controls.Add(lblFormAlt);
        pnlSol.Controls.Add(lblFormBaslik);
        pnlSol.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlSol.Location = new Point(0, 0);
        pnlSol.Name = "pnlSol";
        pnlSol.Size = new Size(380, 716);
        pnlSol.TabIndex = 0;
        // 
        // lblFormBaslik
        // 
        lblFormBaslik.AutoSize = true;
        lblFormBaslik.Location = new Point(22, 18);
        lblFormBaslik.Name = "lblFormBaslik";
        lblFormBaslik.Size = new Size(144, 21);
        lblFormBaslik.TabIndex = 0;
        lblFormBaslik.Text = "Yeni Kiralama";
        // 
        // lblFormAlt
        // 
        lblFormAlt.AutoSize = true;
        lblFormAlt.Location = new Point(22, 44);
        lblFormAlt.MaximumSize = new Size(336, 0);
        lblFormAlt.Name = "lblFormAlt";
        lblFormAlt.Size = new Size(311, 15);
        lblFormAlt.TabIndex = 1;
        lblFormAlt.Text = "Müşteri ve aracı seçin, tarihleri belirleyin.";
        // 
        // lblMusteri
        // 
        lblMusteri.AutoSize = true;
        lblMusteri.Location = new Point(22, 76);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Size = new Size(56, 15);
        lblMusteri.TabIndex = 2;
        lblMusteri.Text = "Müşteri";
        // 
        // cmbMusteri
        // 
        cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMusteri.FormattingEnabled = true;
        cmbMusteri.Location = new Point(22, 95);
        cmbMusteri.Name = "cmbMusteri";
        cmbMusteri.Size = new Size(336, 25);
        cmbMusteri.TabIndex = 3;
        // 
        // lblArac
        // 
        lblArac.AutoSize = true;
        lblArac.Location = new Point(22, 133);
        lblArac.Name = "lblArac";
        lblArac.Size = new Size(84, 15);
        lblArac.TabIndex = 4;
        lblArac.Text = "Müsait araç";
        // 
        // cmbArac
        // 
        cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArac.FormattingEnabled = true;
        cmbArac.Location = new Point(22, 152);
        cmbArac.Name = "cmbArac";
        cmbArac.Size = new Size(336, 25);
        cmbArac.TabIndex = 5;
        // 
        // lblAlis
        // 
        lblAlis.AutoSize = true;
        lblAlis.Location = new Point(22, 190);
        lblAlis.Name = "lblAlis";
        lblAlis.Size = new Size(67, 15);
        lblAlis.TabIndex = 6;
        lblAlis.Text = "Alış tarihi";
        // 
        // dtpAlis
        // 
        dtpAlis.Format = DateTimePickerFormat.Short;
        dtpAlis.Location = new Point(22, 209);
        dtpAlis.Name = "dtpAlis";
        dtpAlis.Size = new Size(336, 25);
        dtpAlis.TabIndex = 7;
        // 
        // lblTeslim
        // 
        lblTeslim.AutoSize = true;
        lblTeslim.Location = new Point(22, 247);
        lblTeslim.Name = "lblTeslim";
        lblTeslim.Size = new Size(85, 15);
        lblTeslim.TabIndex = 8;
        lblTeslim.Text = "Teslim tarihi";
        // 
        // dtpTeslim
        // 
        dtpTeslim.Format = DateTimePickerFormat.Short;
        dtpTeslim.Location = new Point(22, 266);
        dtpTeslim.Name = "dtpTeslim";
        dtpTeslim.Size = new Size(336, 25);
        dtpTeslim.TabIndex = 9;
        // 
        // pnlOzet
        // 
        pnlOzet.Controls.Add(lblOzetToplam);
        pnlOzet.Controls.Add(lblOzetGunluk);
        pnlOzet.Controls.Add(lblOzetGun);
        pnlOzet.Controls.Add(lblOzetBaslik);
        pnlOzet.Location = new Point(22, 312);
        pnlOzet.Name = "pnlOzet";
        pnlOzet.Size = new Size(336, 120);
        pnlOzet.TabIndex = 10;
        // 
        // lblOzetBaslik
        // 
        lblOzetBaslik.AutoSize = true;
        lblOzetBaslik.Location = new Point(16, 12);
        lblOzetBaslik.Name = "lblOzetBaslik";
        lblOzetBaslik.Size = new Size(98, 15);
        lblOzetBaslik.TabIndex = 0;
        lblOzetBaslik.Text = "KİRALAMA ÖZETİ";
        // 
        // lblOzetGun
        // 
        lblOzetGun.AutoSize = true;
        lblOzetGun.Location = new Point(16, 34);
        lblOzetGun.Name = "lblOzetGun";
        lblOzetGun.Size = new Size(38, 15);
        lblOzetGun.TabIndex = 1;
        lblOzetGun.Text = "1 gün";
        // 
        // lblOzetGunluk
        // 
        lblOzetGunluk.AutoSize = true;
        lblOzetGunluk.Location = new Point(16, 60);
        lblOzetGunluk.Name = "lblOzetGunluk";
        lblOzetGunluk.Size = new Size(104, 15);
        lblOzetGunluk.TabIndex = 2;
        lblOzetGunluk.Text = "Günlük 1.200 ₺";
        // 
        // lblOzetToplam
        // 
        lblOzetToplam.AutoSize = true;
        lblOzetToplam.Location = new Point(14, 78);
        lblOzetToplam.Name = "lblOzetToplam";
        lblOzetToplam.Size = new Size(74, 30);
        lblOzetToplam.TabIndex = 3;
        lblOzetToplam.Text = "1.200 ₺";
        // 
        // btnKirala
        // 
        btnKirala.Location = new Point(22, 452);
        btnKirala.Name = "btnKirala";
        btnKirala.Size = new Size(336, 46);
        btnKirala.TabIndex = 11;
        btnKirala.Text = "Kiralamayı Başlat";
        btnKirala.Click += btnKirala_Click;
        // 
        // pnlSag
        // 
        pnlSag.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlSag.Controls.Add(dgvKiralamalar);
        pnlSag.Controls.Add(btnTeslimAl);
        pnlSag.Controls.Add(cmbFiltre);
        pnlSag.Controls.Add(lblFiltre);
        pnlSag.Controls.Add(lblListeBaslik);
        pnlSag.Location = new Point(400, 0);
        pnlSag.Name = "pnlSag";
        pnlSag.Size = new Size(632, 716);
        pnlSag.TabIndex = 1;
        // 
        // lblListeBaslik
        // 
        lblListeBaslik.AutoSize = true;
        lblListeBaslik.Location = new Point(22, 18);
        lblListeBaslik.Name = "lblListeBaslik";
        lblListeBaslik.Size = new Size(158, 21);
        lblListeBaslik.TabIndex = 0;
        lblListeBaslik.Text = "Kiralama Kayıtları";
        // 
        // lblFiltre
        // 
        lblFiltre.AutoSize = true;
        lblFiltre.Location = new Point(22, 56);
        lblFiltre.Name = "lblFiltre";
        lblFiltre.Size = new Size(47, 15);
        lblFiltre.TabIndex = 1;
        lblFiltre.Text = "Durum";
        // 
        // cmbFiltre
        // 
        cmbFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFiltre.FormattingEnabled = true;
        cmbFiltre.Location = new Point(72, 48);
        cmbFiltre.Name = "cmbFiltre";
        cmbFiltre.Size = new Size(160, 25);
        cmbFiltre.TabIndex = 2;
        // 
        // btnTeslimAl
        // 
        btnTeslimAl.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTeslimAl.Location = new Point(480, 44);
        btnTeslimAl.Name = "btnTeslimAl";
        btnTeslimAl.Size = new Size(130, 36);
        btnTeslimAl.TabIndex = 3;
        btnTeslimAl.Text = "Teslim Al";
        btnTeslimAl.Click += btnTeslimAl_Click;
        // 
        // dgvKiralamalar
        // 
        dgvKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvKiralamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvKiralamalar.Location = new Point(22, 96);
        dgvKiralamalar.Name = "dgvKiralamalar";
        dgvKiralamalar.Size = new Size(588, 598);
        dgvKiralamalar.TabIndex = 4;
        // 
        // KiralamalarSayfasi
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSag);
        Controls.Add(pnlSol);
        Font = new Font("Segoe UI", 9F);
        Name = "KiralamalarSayfasi";
        Size = new Size(1032, 716);
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        pnlOzet.ResumeLayout(false);
        pnlOzet.PerformLayout();
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).EndInit();
        ResumeLayout(false);
    }
}
