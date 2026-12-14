using TestMaker.Core.Data;

namespace TestMaker.App.Views;

/// <summary>At-a-glance numbers, upcoming test slots and the five-step workflow.</summary>
public partial class DashboardView : UserControl, IRefreshable
{
    public DashboardView()
    {
        InitializeComponent();
        Theme.Apply(this);
    }

    public void RefreshData()
    {
        var s = StatsRepository.Get();
        flpTiles.SuspendLayout();
        flpTiles.Controls.Clear();
        AddTile("Students", s.Students.ToString(), "imported");
        AddTile("Placement drives", s.Drives.ToString(), "created");
        AddTile("Labs", s.Labs.ToString(), $"{s.PcsAvailable} PCs ready");
        AddTile("PCs under maintenance", s.PcsUnderMaintenance.ToString(), "skipped by allocation", s.PcsUnderMaintenance > 0 ? Theme.Warning : null);
        AddTile("Upcoming slots", s.UpcomingSlots.ToString(), "from today");
        AddTile("Seats allocated", s.SeatsAllocated.ToString(), "across all drives");
        AddTile("Question bank", s.QuestionsInBank.ToString(), "mock test questions");
        flpTiles.ResumeLayout();

        gridUpcoming.DataSource = StatsRepository.UpcomingSchedule();
        var dateColumn = gridUpcoming.Columns["Date"];
        if (dateColumn != null) dateColumn.DefaultCellStyle.Format = "ddd, dd MMM yyyy";
        lblNoUpcoming.Visible = gridUpcoming.Rows.Count == 0;
    }

    /// <summary>Creates one number tile (built in code because the tiles depend on data).</summary>
    private void AddTile(string caption, string value, string note, Color? accent = null)
    {
        var tile = new Panel
        {
            Size = new Size(200, 104),
            Margin = new Padding(0, 0, 14, 14),
            BackColor = Theme.Surface,
            Padding = new Padding(14, 10, 10, 8)
        };
        tile.Paint += (_, e) =>
        {
            using var pen = new Pen(accent ?? Theme.Accent, 4);
            e.Graphics.DrawLine(pen, 0, 0, 0, tile.Height);     // coloured left edge
        };
        tile.Controls.Add(new Label { Text = note, Dock = DockStyle.Top, ForeColor = Theme.TextMuted, Height = 22 });
        tile.Controls.Add(new Label { Text = value, Dock = DockStyle.Top, Font = new Font("Segoe UI Semibold", 22F), ForeColor = accent ?? Theme.Navy, Height = 44 });
        tile.Controls.Add(new Label { Text = caption, Dock = DockStyle.Top, ForeColor = Theme.Navy, Height = 22 });
        flpTiles.Controls.Add(tile);
    }
}
