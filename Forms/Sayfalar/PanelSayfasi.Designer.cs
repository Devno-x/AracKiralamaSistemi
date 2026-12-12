namespace AracKiralamaSistemi.Forms.Sayfalar;

partial class PanelSayfasi
{
    private System.ComponentModel.IContainer components = null;
    private Label lblBaslik;
    private Label lblAltBaslik;
    private Panel pnlKart1;
    private Label lblKart1Baslik;
    private Label lblKart1Deger;
    private Label lblKart1Alt;
    private Panel pnlKart2;
    private Label lblKart2Baslik;
    private Label lblKart2Deger;
    private Label lblKart2Alt;
    private Panel pnlKart3;
    private Label lblKart3Baslik;
    private Label lblKart3Deger;
    private Label lblKart3Alt;
    private Panel pnlKart4;
    private Label lblKart4Baslik;
    private Label lblKart4Deger;
    private Label lblKart4Alt;
    private Panel pnlSonKiralamalar;
    private Label lblSonBaslik;
    private Label lblSonAlt;
    private DataGridView dgvSonKiralamalar;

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
        lblBaslik = new Label();
        lblAltBaslik = new Label();
        pnlKart1 = new Panel();
        lblKart1Baslik = new Label();
        lblKart1Deger = new Label();
        lblKart1Alt = new Label();
        pnlKart2 = new Panel();
        lblKart2Baslik = new Label();
        lblKart2Deger = new Label();
        lblKart2Alt = new Label();
        pnlKart3 = new Panel();
        lblKart3Baslik = new Label();
        lblKart3Deger = new Label();
        lblKart3Alt = new Label();
        pnlKart4 = new Panel();
        lblKart4Baslik = new Label();
        lblKart4Deger = new Label();
        lblKart4Alt = new Label();
        pnlSonKiralamalar = new Panel();
        dgvSonKiralamalar = new DataGridView();
        lblSonBaslik = new Label();
        lblSonAlt = new Label();
        pnlKart1.SuspendLayout();
        pnlKart2.SuspendLayout();
        pnlKart3.SuspendLayout();
        pnlKart4.SuspendLayout();
        pnlSonKiralamalar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSonKiralamalar).BeginInit();
        SuspendLayout();
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Location = new Point(0, 0);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(169, 30);
        lblBaslik.TabIndex = 0;
        lblBaslik.Text = "Hoş geldiniz";
        // 
        // lblAltBaslik
        // 
        lblAltBaslik.AutoSize = true;
        lblAltBaslik.Location = new Point(2, 38);
        lblAltBaslik.Name = "lblAltBaslik";
        lblAltBaslik.Size = new Size(302, 15);
        lblAltBaslik.TabIndex = 1;
        lblAltBaslik.Text = "Araç filonuzun ve kiralamaların güncel özeti";
        // 
        // pnlKart1
        // 
        pnlKart1.Controls.Add(lblKart1Alt);
        pnlKart1.Controls.Add(lblKart1Deger);
        pnlKart1.Controls.Add(lblKart1Baslik);
        pnlKart1.Location = new Point(0, 76);
        pnlKart1.Name = "pnlKart1";
        pnlKart1.Size = new Size(246, 120);
        pnlKart1.TabIndex = 2;
        // 
        // lblKart1Baslik
        // 
        lblKart1Baslik.AutoSize = true;
        lblKart1Baslik.Location = new Point(20, 16);
        lblKart1Baslik.Name = "lblKart1Baslik";
        lblKart1Baslik.Size = new Size(84, 15);
        lblKart1Baslik.TabIndex = 0;
        lblKart1Baslik.Text = "TOPLAM ARAÇ";
        // 
        // lblKart1Deger
        // 
        lblKart1Deger.AutoSize = true;
        lblKart1Deger.Location = new Point(18, 38);
        lblKart1Deger.Name = "lblKart1Deger";
        lblKart1Deger.Size = new Size(39, 41);
        lblKart1Deger.TabIndex = 1;
        lblKart1Deger.Text = "0";
        // 
        // lblKart1Alt
        // 
        lblKart1Alt.AutoSize = true;
        lblKart1Alt.Font = new Font("Segoe UI", 8.5F);
        lblKart1Alt.Location = new Point(20, 90);
        lblKart1Alt.Name = "lblKart1Alt";
        lblKart1Alt.Size = new Size(110, 15);
        lblKart1Alt.TabIndex = 2;
        lblKart1Alt.Text = "Filodaki araç sayısı";
        // 
        // pnlKart2
        // 
        pnlKart2.Controls.Add(lblKart2Alt);
        pnlKart2.Controls.Add(lblKart2Deger);
        pnlKart2.Controls.Add(lblKart2Baslik);
        pnlKart2.Location = new Point(262, 76);
        pnlKart2.Name = "pnlKart2";
        pnlKart2.Size = new Size(246, 120);
        pnlKart2.TabIndex = 3;
        // 
        // lblKart2Baslik
        // 
        lblKart2Baslik.AutoSize = true;
        lblKart2Baslik.Location = new Point(20, 16);
        lblKart2Baslik.Name = "lblKart2Baslik";
        lblKart2Baslik.Size = new Size(54, 15);
        lblKart2Baslik.TabIndex = 0;
        lblKart2Baslik.Text = "MÜSAİT";
        // 
        // lblKart2Deger
        // 
        lblKart2Deger.AutoSize = true;
        lblKart2Deger.Location = new Point(18, 38);
        lblKart2Deger.Name = "lblKart2Deger";
        lblKart2Deger.Size = new Size(39, 41);
        lblKart2Deger.TabIndex = 1;
        lblKart2Deger.Text = "0";
        // 
        // lblKart2Alt
        // 
        lblKart2Alt.AutoSize = true;
        lblKart2Alt.Font = new Font("Segoe UI", 8.5F);
        lblKart2Alt.Location = new Point(20, 90);
        lblKart2Alt.Name = "lblKart2Alt";
        lblKart2Alt.Size = new Size(100, 15);
        lblKart2Alt.TabIndex = 2;
        lblKart2Alt.Text = "Kiralamaya hazır";
        // 
        // pnlKart3
        // 
        pnlKart3.Controls.Add(lblKart3Alt);
        pnlKart3.Controls.Add(lblKart3Deger);
        pnlKart3.Controls.Add(lblKart3Baslik);
        pnlKart3.Location = new Point(524, 76);
        pnlKart3.Name = "pnlKart3";
        pnlKart3.Size = new Size(246, 120);
        pnlKart3.TabIndex = 4;
        // 
        // lblKart3Baslik
        // 
        lblKart3Baslik.AutoSize = true;
        lblKart3Baslik.Location = new Point(20, 16);
        lblKart3Baslik.Name = "lblKart3Baslik";
        lblKart3Baslik.Size = new Size(46, 15);
        lblKart3Baslik.TabIndex = 0;
        lblKart3Baslik.Text = "KİRADA";
        // 
        // lblKart3Deger
        // 
        lblKart3Deger.AutoSize = true;
        lblKart3Deger.Location = new Point(18, 38);
        lblKart3Deger.Name = "lblKart3Deger";
        lblKart3Deger.Size = new Size(39, 41);
        lblKart3Deger.TabIndex = 1;
        lblKart3Deger.Text = "0";
        // 
        // lblKart3Alt
        // 
        lblKart3Alt.AutoSize = true;
        lblKart3Alt.Font = new Font("Segoe UI", 8.5F);
        lblKart3Alt.Location = new Point(20, 90);
        lblKart3Alt.Name = "lblKart3Alt";
        lblKart3Alt.Size = new Size(112, 15);
        lblKart3Alt.TabIndex = 2;
        lblKart3Alt.Text = "Aktif kiralamada";
        // 
        // pnlKart4
        // 
        pnlKart4.Controls.Add(lblKart4Alt);
        pnlKart4.Controls.Add(lblKart4Deger);
        pnlKart4.Controls.Add(lblKart4Baslik);
        pnlKart4.Location = new Point(786, 76);
        pnlKart4.Name = "pnlKart4";
        pnlKart4.Size = new Size(246, 120);
        pnlKart4.TabIndex = 5;
        // 
        // lblKart4Baslik
        // 
        lblKart4Baslik.AutoSize = true;
        lblKart4Baslik.Location = new Point(20, 16);
        lblKart4Baslik.Name = "lblKart4Baslik";
        lblKart4Baslik.Size = new Size(82, 15);
        lblKart4Baslik.TabIndex = 0;
        lblKart4Baslik.Text = "BU AY GELİR";
        // 
        // lblKart4Deger
        // 
        lblKart4Deger.AutoSize = true;
        lblKart4Deger.Location = new Point(18, 38);
        lblKart4Deger.Name = "lblKart4Deger";
        lblKart4Deger.Size = new Size(39, 41);
        lblKart4Deger.TabIndex = 1;
        lblKart4Deger.Text = "0";
        // 
        // lblKart4Alt
        // 
        lblKart4Alt.AutoSize = true;
        lblKart4Alt.Font = new Font("Segoe UI", 8.5F);
        lblKart4Alt.Location = new Point(20, 90);
        lblKart4Alt.Name = "lblKart4Alt";
        lblKart4Alt.Size = new Size(128, 15);
        lblKart4Alt.TabIndex = 2;
        lblKart4Alt.Text = "Bu ayki kiralama toplamı";
        // 
        // pnlSonKiralamalar
        // 
        pnlSonKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlSonKiralamalar.Controls.Add(dgvSonKiralamalar);
        pnlSonKiralamalar.Controls.Add(lblSonAlt);
        pnlSonKiralamalar.Controls.Add(lblSonBaslik);
        pnlSonKiralamalar.Location = new Point(0, 216);
        pnlSonKiralamalar.Name = "pnlSonKiralamalar";
        pnlSonKiralamalar.Size = new Size(1032, 500);
        pnlSonKiralamalar.TabIndex = 6;
        // 
        // lblSonBaslik
        // 
        lblSonBaslik.AutoSize = true;
        lblSonBaslik.Location = new Point(22, 18);
        lblSonBaslik.Name = "lblSonBaslik";
        lblSonBaslik.Size = new Size(120, 21);
        lblSonBaslik.TabIndex = 0;
        lblSonBaslik.Text = "Son Kiralamalar";
        // 
        // lblSonAlt
        // 
        lblSonAlt.AutoSize = true;
        lblSonAlt.Font = new Font("Segoe UI", 8.5F);
        lblSonAlt.Location = new Point(22, 44);
        lblSonAlt.Name = "lblSonAlt";
        lblSonAlt.Size = new Size(158, 15);
        lblSonAlt.TabIndex = 1;
        lblSonAlt.Text = "En güncel kiralama hareketleri";
        // 
        // dgvSonKiralamalar
        // 
        dgvSonKiralamalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSonKiralamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvSonKiralamalar.Location = new Point(22, 68);
        dgvSonKiralamalar.Name = "dgvSonKiralamalar";
        dgvSonKiralamalar.Size = new Size(988, 410);
        dgvSonKiralamalar.TabIndex = 2;
        // 
        // PanelSayfasi
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlSonKiralamalar);
        Controls.Add(pnlKart4);
        Controls.Add(pnlKart3);
        Controls.Add(pnlKart2);
        Controls.Add(pnlKart1);
        Controls.Add(lblAltBaslik);
        Controls.Add(lblBaslik);
        Font = new Font("Segoe UI", 9F);
        Name = "PanelSayfasi";
        Size = new Size(1032, 716);
        pnlKart1.ResumeLayout(false);
        pnlKart1.PerformLayout();
        pnlKart2.ResumeLayout(false);
        pnlKart2.PerformLayout();
        pnlKart3.ResumeLayout(false);
        pnlKart3.PerformLayout();
        pnlKart4.ResumeLayout(false);
        pnlKart4.PerformLayout();
        pnlSonKiralamalar.ResumeLayout(false);
        pnlSonKiralamalar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSonKiralamalar).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
