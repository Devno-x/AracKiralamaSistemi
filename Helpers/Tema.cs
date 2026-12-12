using System.Drawing.Drawing2D;

namespace AracKiralamaSistemi.Helpers;

/// <summary>
/// Uygulamanın görsel dili: renkler, yazı tipleri ve ortak kontrol stilleri.
/// Tasarım değişikliği gerektiğinde tek yerden güncellenir.
/// </summary>
public static class Tema
{
    public static readonly Color ArkaPlan = Color.FromArgb(241, 245, 249);
    public static readonly Color Yuzey = Color.White;
    public static readonly Color Kenar = Color.FromArgb(226, 232, 240);
    public static readonly Color Metin = Color.FromArgb(15, 23, 42);
    public static readonly Color IkincilMetin = Color.FromArgb(100, 116, 139);
    public static readonly Color Vurgu = Color.FromArgb(37, 99, 235);
    public static readonly Color VurguKoyu = Color.FromArgb(29, 78, 216);
    public static readonly Color VurguAcik = Color.FromArgb(219, 234, 254);
    public static readonly Color Basari = Color.FromArgb(22, 163, 74);
    public static readonly Color Uyari = Color.FromArgb(217, 119, 6);
    public static readonly Color Tehlike = Color.FromArgb(220, 38, 38);
    public static readonly Color Sidebar = Color.FromArgb(15, 23, 42);
    public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);

    public static readonly Font BaslikFont = new("Segoe UI Semibold", 20f);
    public static readonly Font AltBaslikFont = new("Segoe UI", 10f);
    public static readonly Font KartBaslikFont = new("Segoe UI", 9.5f);
    public static readonly Font KartDegerFont = new("Segoe UI Semibold", 24f);
    public static readonly Font ButonFont = new("Segoe UI Semibold", 9.5f);
    public static readonly Font AlanFont = new("Segoe UI", 10f);

    public static void Yuvarlat(Control kontrol, int yaricap = 12)
    {
        if (kontrol.Width <= 0 || kontrol.Height <= 0)
        {
            return;
        }

        var yol = new GraphicsPath();
        var alan = new Rectangle(0, 0, kontrol.Width, kontrol.Height);
        var cap = yaricap * 2;

        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();

        kontrol.Region = new Region(yol);
    }

    /// <summary>Beyaz zeminli, ince kenarlı ve yuvarlak köşeli kart paneli.</summary>
    public static void Kart(Panel panel)
    {
        panel.BackColor = Yuzey;
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var kalem = new Pen(Kenar);
            var alan = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            using var yol = YuvarlakYol(alan, 12);
            e.Graphics.DrawPath(kalem, yol);
        };
        panel.Resize += (_, _) => Yuvarlat(panel);
        Yuvarlat(panel);
    }

    public static void BirincilButon(Button buton) =>
        ButonStili(buton, Vurgu, Color.White, VurguKoyu);

    public static void IkincilButon(Button buton) =>
        ButonStili(buton, Color.FromArgb(226, 232, 240), Metin, Color.FromArgb(203, 213, 225));

    public static void TehlikeButonu(Button buton) =>
        ButonStili(buton, Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), Color.FromArgb(254, 202, 202));

    /// <summary>Birincil butonu, pasif görünümüyle birlikte açar veya kapatır.</summary>
    public static void BirincilButonDurumu(Button buton, bool etkin)
    {
        buton.Enabled = etkin;
        buton.BackColor = etkin ? Vurgu : Color.FromArgb(203, 213, 225);
        buton.ForeColor = etkin ? Color.White : Color.FromArgb(100, 116, 139);
    }

    private static void ButonStili(Button buton, Color arkaPlan, Color yazi, Color uzerineGelince)
    {
        buton.FlatStyle = FlatStyle.Flat;
        buton.FlatAppearance.BorderSize = 0;
        buton.BackColor = arkaPlan;
        buton.ForeColor = yazi;
        buton.Font = ButonFont;
        buton.Cursor = Cursors.Hand;
        buton.UseVisualStyleBackColor = false;

        buton.MouseEnter += (_, _) => buton.BackColor = uzerineGelince;
        buton.MouseLeave += (_, _) => buton.BackColor = arkaPlan;

        buton.Resize += (_, _) => Yuvarlat(buton, 8);
        Yuvarlat(buton, 8);
    }

    public static void Alan(TextBox kutu)
    {
        kutu.BorderStyle = BorderStyle.FixedSingle;
        kutu.BackColor = Yuzey;
        kutu.ForeColor = Metin;
        kutu.Font = AlanFont;
    }

    public static void Secim(ComboBox kutu)
    {
        kutu.FlatStyle = FlatStyle.Standard;
        kutu.BackColor = Yuzey;
        kutu.ForeColor = Metin;
        kutu.Font = AlanFont;
    }

    public static void Tarih(DateTimePicker secici)
    {
        secici.Font = AlanFont;
        secici.CalendarForeColor = Metin;
        secici.CalendarMonthBackground = Yuzey;
    }

    public static void Grid(DataGridView grid)
    {
        grid.BackgroundColor = Yuzey;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Kenar;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoGenerateColumns = false;
        grid.ColumnHeadersHeight = 42;
        grid.RowTemplate.Height = 38;
        grid.Font = new Font("Segoe UI", 9.25f);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = IkincilMetin;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9f);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = IkincilMetin;
        grid.DefaultCellStyle.BackColor = Yuzey;
        grid.DefaultCellStyle.ForeColor = Metin;
        grid.DefaultCellStyle.SelectionBackColor = VurguAcik;
        grid.DefaultCellStyle.SelectionForeColor = Metin;
        grid.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255);
    }

    public static Label Etiket(string metin) => new()
    {
        Text = metin,
        AutoSize = true,
        ForeColor = IkincilMetin,
        Font = new Font("Segoe UI", 9f),
        BackColor = Color.Transparent
    };

    public static void KolonEkle(DataGridView grid, string baslik, string ozellik, int agirlik, string? bicim = null)
    {
        var kolon = new DataGridViewTextBoxColumn
        {
            HeaderText = baslik,
            DataPropertyName = ozellik,
            Name = "col" + ozellik,
            FillWeight = agirlik,
            MinimumWidth = 60,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };

        if (!string.IsNullOrWhiteSpace(bicim))
        {
            kolon.DefaultCellStyle.Format = bicim;
            kolon.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        grid.Columns.Add(kolon);
    }

    /// <summary>Araç listesinde fotoğrafı küçük resim olarak gösteren sütun.</summary>
    public static void ResimKolonu(DataGridView grid, string baslik, string ozellik, int genislik)
    {
        grid.RowTemplate.Height = 56;

        var kolon = new DataGridViewImageColumn
        {
            HeaderText = baslik,
            DataPropertyName = ozellik,
            Name = "col" + ozellik,
            FillWeight = 12,
            MinimumWidth = genislik,
            Width = genislik,
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            ValuesAreIcons = false,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { NullValue = null, Padding = new Padding(6, 4, 6, 4) }
        };

        grid.Columns.Add(kolon);
    }

    private static GraphicsPath YuvarlakYol(Rectangle alan, int yaricap)
    {
        var yol = new GraphicsPath();
        var cap = yaricap * 2;
        yol.AddArc(alan.X, alan.Y, cap, cap, 180, 90);
        yol.AddArc(alan.Right - cap, alan.Y, cap, cap, 270, 90);
        yol.AddArc(alan.Right - cap, alan.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(alan.X, alan.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
