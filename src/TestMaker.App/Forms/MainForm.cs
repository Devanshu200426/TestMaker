using TestMaker.App.Views;

namespace TestMaker.App.Forms;

/// <summary>Main window: navigation on the left, the selected screen on the right.</summary>
public partial class MainForm : Form
{
    private readonly Dictionary<Button, Func<UserControl>> _factories;
    private readonly Dictionary<Button, UserControl> _views = new();
    private Button? _current;

    public MainForm(string username, string displayName)
    {
        InitializeComponent();
        Theme.Apply(this);
        AppServices.CurrentUser = username;
        lblUser.Text = "Signed in as\n" + displayName;
        lblUser.ForeColor = Color.FromArgb(203, 213, 225);
        lblLogo.ForeColor = Color.White;

        // Screens are created the first time they are opened
        _factories = new Dictionary<Button, Func<UserControl>>
        {
            [btnDashboard] = () => new DashboardView(),
            [btnStudents] = () => new StudentsView(),
            [btnDrives] = () => new DrivesView(),
            [btnLabs] = () => new LabsView(),
            [btnAllocation] = () => new AllocationView(),
            [btnMockTests] = () => new MockTestView(),
            [btnAskData] = () => new AskDataView(),
            [btnEmails] = () => new EmailView(),
            [btnSettings] = () => new SettingsView(),
        };
        foreach (var button in _factories.Keys) button.Click += Nav_Click;
    }

    private void MainForm_Shown(object? sender, EventArgs e) => Navigate(btnDashboard);

    private void Nav_Click(object? sender, EventArgs e)
    {
        if (sender is Button b) Navigate(b);
    }

    private void Navigate(Button button)
    {
        if (_current != null) _current.BackColor = Theme.Navy;
        _current = button;
        button.BackColor = Theme.Accent;

        if (!_views.TryGetValue(button, out var view))
        {
            view = _factories[button]();
            view.Dock = DockStyle.Fill;
            _views[button] = view;
        }

        pnlContent.SuspendLayout();
        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(view);
        pnlContent.ResumeLayout();

        // Reload data every time a screen is opened, so it reflects changes made elsewhere
        if (view is IRefreshable r) Ui.Try(this, r.RefreshData);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        Hide();
        using var login = new LoginForm();
        if (login.ShowDialog() == DialogResult.OK)
        {
            AppServices.CurrentUser = login.Username;
            lblUser.Text = "Signed in as\n" + login.DisplayName;
            Show();
            Navigate(btnDashboard);
        }
        else
        {
            Close();
        }
    }
}
