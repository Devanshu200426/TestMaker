namespace TestMaker.App;

/// <summary>
/// Colours and styling applied at runtime, so every screen looks consistent.
/// Mark controls in the designer with Tag = "primary", "danger", "title", "subtitle", "muted" or "nav".
/// </summary>
internal static class Theme
{
    public static readonly Color Navy = Color.FromArgb(30, 41, 59);
    public static readonly Color NavyHover = Color.FromArgb(51, 65, 85);
    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color AccentDark = Color.FromArgb(29, 78, 216);
    public static readonly Color Danger = Color.FromArgb(220, 38, 38);
    public static readonly Color Success = Color.FromArgb(22, 163, 74);
    public static readonly Color Warning = Color.FromArgb(217, 119, 6);
    public static readonly Color Surface = Color.FromArgb(248, 250, 252);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
    public static readonly Color GridHeader = Color.FromArgb(241, 245, 249);
    public static readonly Color GridSelection = Color.FromArgb(219, 234, 254);

    public static void Apply(Control root)
    {
        foreach (Control c in All(root)) StyleOne(c);
    }

    private static IEnumerable<Control> All(Control root)
    {
        yield return root;
        foreach (Control child in root.Controls)
            foreach (var c in All(child))
                yield return c;
    }

    private static void StyleOne(Control c)
    {
        string tag = c.Tag as string ?? "";
        switch (c)
        {
            case Button b when tag == "nav":
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = NavyHover;
                b.BackColor = Navy;
                b.ForeColor = Color.White;
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(18, 0, 0, 0);
                b.Cursor = Cursors.Hand;
                break;
            case Button b:
                b.FlatStyle = FlatStyle.Flat;
                b.Cursor = Cursors.Hand;
                b.Height = Math.Max(b.Height, 32);
                if (tag == "primary")
                {
                    b.BackColor = Accent; b.ForeColor = Color.White;
                    b.FlatAppearance.BorderSize = 0;
                    b.FlatAppearance.MouseOverBackColor = AccentDark;
                }
                else if (tag == "danger")
                {
                    b.BackColor = Color.White; b.ForeColor = Danger;
                    b.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
                }
                else
                {
                    b.BackColor = Color.White; b.ForeColor = Navy;
                    b.FlatAppearance.BorderColor = Border;
                    b.FlatAppearance.MouseOverBackColor = Surface;
                }
                break;
            case Label l when tag == "title":
                l.Font = new Font("Segoe UI Semibold", 16F);
                l.ForeColor = Navy;
                break;
            case Label l when tag == "subtitle" || tag == "muted":
                l.ForeColor = TextMuted;
                break;
            case DataGridView g:
                StyleGrid(g);
                break;
        }
    }

    public static void StyleGrid(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Border;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
        g.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = GridHeader;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75F);
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        g.DefaultCellStyle.SelectionBackColor = GridSelection;
        g.DefaultCellStyle.SelectionForeColor = Navy;
        g.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
        g.AlternatingRowsDefaultCellStyle.BackColor = Surface;
        g.RowHeadersVisible = false;
        g.RowTemplate.Height = 28;
        g.AllowUserToResizeRows = false;
    }
}
