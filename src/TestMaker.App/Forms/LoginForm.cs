using System.ComponentModel;
using TestMaker.Core.Data;
using TestMaker.Core.Services;

namespace TestMaker.App.Forms;

/// <summary>
/// Admin login. On the very first run (no users in the database) it switches to
/// "create admin account" mode. Five wrong passwords lock the form for 30 seconds.
/// </summary>
public partial class LoginForm : Form
{
    private bool _setupMode;
    private int _failedAttempts;

    // Runtime-only values: tell the WinForms designer not to serialize them (analyzer rule WFO1000)
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Username { get; private set; } = "";

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string DisplayName { get; private set; } = "";

    public LoginForm()
    {
        InitializeComponent();
        Theme.Apply(this);
        lblBrand.ForeColor = Color.White;
        lblTagline.ForeColor = Color.FromArgb(203, 213, 225);
    }

    private void LoginForm_Shown(object? sender, EventArgs e) => CheckDatabase();

    /// <summary>Checks the database connection and whether an admin account exists yet.</summary>
    private void CheckDatabase()
    {
        lblStatus.Text = "";
        try
        {
            using (new WaitCursor())
                _setupMode = !UserRepository.AnyUsers();
            btnLogin.Enabled = true;
        }
        catch (Exception ex)
        {
            btnLogin.Enabled = false;
            Ui.SetStatus(lblStatus, Db.Explain(ex) + "\nClick 'Database settings' to fix this.", ok: false);
            return;
        }

        lblFullName.Visible = txtFullName.Visible = _setupMode;
        lblConfirm.Visible = txtConfirm.Visible = _setupMode;
        lblHeading.Text = _setupMode ? "Create the admin account" : "Sign in";
        lblHint.Text = _setupMode
            ? "First run: choose a username and a password (8+ characters, letters and numbers)."
            : "Placement cell administrators only.";
        btnLogin.Text = _setupMode ? "Create account" : "Sign in";
        (_setupMode ? txtFullName : txtUsername).Focus();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string user = txtUsername.Text.Trim();
        string pass = txtPassword.Text;
        if (user.Length == 0 || pass.Length == 0)
        {
            Ui.SetStatus(lblStatus, "Enter username and password.", ok: false);
            return;
        }

        if (_setupMode) CreateAdmin(user, pass);
        else SignIn(user, pass);
    }

    private void CreateAdmin(string user, string pass)
    {
        if (PasswordHasher.CheckStrength(pass) is string weak) { Ui.SetStatus(lblStatus, weak, ok: false); return; }
        if (pass != txtConfirm.Text) { Ui.SetStatus(lblStatus, "The two passwords do not match.", ok: false); return; }

        if (!Ui.Try(this, () => UserRepository.Create(user, pass, txtFullName.Text.Trim()))) return;
        Finish(user, txtFullName.Text.Trim().Length > 0 ? txtFullName.Text.Trim() : user);
    }

    private void SignIn(string user, string pass)
    {
        string? name = null;
        if (!Ui.Try(this, () => name = UserRepository.Authenticate(user, pass))) return;

        if (name != null)
        {
            Finish(user, name);
            return;
        }

        _failedAttempts++;
        txtPassword.Clear();
        txtPassword.Focus();
        if (_failedAttempts >= 5)
        {
            btnLogin.Enabled = false;
            lockTimer.Start();
            Ui.SetStatus(lblStatus, "Too many wrong attempts. Try again in 30 seconds.", ok: false);
        }
        else
        {
            Ui.SetStatus(lblStatus, "Wrong username or password.", ok: false);
        }
    }

    private void lockTimer_Tick(object? sender, EventArgs e)
    {
        lockTimer.Stop();
        _failedAttempts = 0;
        btnLogin.Enabled = true;
        lblStatus.Text = "";
    }

    private void Finish(string user, string displayName)
    {
        Username = user;
        DisplayName = displayName;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void lnkSettings_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var dlg = new SettingsDialog();
        dlg.ShowDialog(this);
        CheckDatabase();
    }
}
