using TestMaker.App.Forms;
using TestMaker.Core.AI;
using TestMaker.Core.Config;
using TestMaker.Core.Data;
using TestMaker.Core.Services;

namespace TestMaker.App.Views;

/// <summary>Database connection, AI provider keys, institute details and the admin password.</summary>
public partial class SettingsView : UserControl, IRefreshable
{
    public SettingsView() : this(false) { }

    public SettingsView(bool beforeLogin)
    {
        InitializeComponent();
        Theme.Apply(this);
        cboServer.Items.AddRange(new object[] { @".\SQLEXPRESS", @"(localdb)\MSSQLLocalDB", "localhost", "." });
        cboProvider.Items.AddRange(new object[] { "Gemini", "OpenAI" });
        grpAccount.Visible = !beforeLogin;
        lblPath.Text = "Settings file: " + AppServices.Store.FilePath + "  (API keys and SQL password are encrypted with Windows DPAPI)";
    }

    public void RefreshData()
    {
        var s = AppServices.Settings;
        cboServer.Text = s.SqlServer;
        txtDatabase.Text = s.DatabaseName;
        rdoWindows.Checked = s.UseWindowsAuth;
        rdoSql.Checked = !s.UseWindowsAuth;
        txtSqlUser.Text = s.SqlUser;
        txtSqlPassword.Text = s.SqlPassword;
        cboProvider.SelectedItem = s.IsOpenAi ? "OpenAI" : "Gemini";
        txtGeminiKey.Text = s.GeminiApiKey;
        txtGeminiModel.Text = s.GeminiModel;
        txtOpenAiKey.Text = s.OpenAiApiKey;
        txtOpenAiModel.Text = s.OpenAiModel;
        txtInstitute.Text = s.InstituteName;
        txtSignature.Text = s.EmailSignature;
        UpdateAuthFields();
    }

    /// <summary>Settings as currently typed on screen (not yet saved).</summary>
    private AppSettings FromScreen()
    {
        var s = AppServices.Settings.Clone();
        s.SqlServer = cboServer.Text.Trim();
        s.DatabaseName = txtDatabase.Text.Trim().Length > 0 ? txtDatabase.Text.Trim() : "TestMakerDB";
        s.UseWindowsAuth = rdoWindows.Checked;
        s.SqlUser = txtSqlUser.Text.Trim();
        s.SqlPassword = txtSqlPassword.Text;
        s.AiProvider = cboProvider.SelectedItem as string ?? "Gemini";
        s.GeminiApiKey = txtGeminiKey.Text.Trim();
        s.GeminiModel = txtGeminiModel.Text.Trim().Length > 0 ? txtGeminiModel.Text.Trim() : new AppSettings().GeminiModel;
        s.OpenAiApiKey = txtOpenAiKey.Text.Trim();
        s.OpenAiModel = txtOpenAiModel.Text.Trim().Length > 0 ? txtOpenAiModel.Text.Trim() : new AppSettings().OpenAiModel;
        s.InstituteName = txtInstitute.Text.Trim();
        s.EmailSignature = txtSignature.Text.Trim();
        return s;
    }

    private void Auth_CheckedChanged(object? sender, EventArgs e) => UpdateAuthFields();

    private void UpdateAuthFields() => txtSqlUser.Enabled = txtSqlPassword.Enabled = rdoSql.Checked;

    private void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            AppServices.SaveSettings(FromScreen());
            Ui.SetStatus(lblSaveStatus, "Settings saved.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            Ui.SetStatus(lblSaveStatus, "Could not save: " + ex.Message, ok: false);
        }
    }

    private void btnTestDb_Click(object? sender, EventArgs e)
    {
        var s = FromScreen();
        try
        {
            using (new WaitCursor()) Ui.SetStatus(lblDbStatus, DatabaseInstaller.TestConnection(s));
        }
        catch (Exception ex)
        {
            Db.Settings = s;   // so Db.Explain names the server being tested
            Ui.SetStatus(lblDbStatus, Db.Explain(ex), ok: false);
            Db.Settings = AppServices.Settings;
        }
    }

    private void btnCreateDb_Click(object? sender, EventArgs e)
    {
        var s = FromScreen();
        try
        {
            bool created;
            using (new WaitCursor()) created = DatabaseInstaller.EnsureDatabase(s);
            AppServices.SaveSettings(s);   // the connection works, so keep these settings
            Ui.SetStatus(lblDbStatus, created
                ? $"Database '{s.DatabaseName}' created and tables set up. Settings saved."
                : $"Database '{s.DatabaseName}' is up to date. Settings saved.");
        }
        catch (Exception ex)
        {
            Ui.SetStatus(lblDbStatus, Db.Explain(ex), ok: false);
        }
    }

    private async void btnTestAi_Click(object? sender, EventArgs e)
    {
        var s = FromScreen();
        string provider = "";
        bool ok = await Ui.RunAsync(this, lblAiStatus, $"Contacting {s.AiProvider}...", async () =>
        {
            var client = LlmClientFactory.Create(s);
            provider = client.ProviderName;
            string reply = await client.CompleteJsonAsync("Reply with JSON only.", "Return exactly {\"ok\": true}");
            using var _ = JsonReply.Parse(reply);   // throws if the reply is not JSON
        }, btnTestAi);
        if (ok) Ui.SetStatus(lblAiStatus, $"{provider} is working. Remember to click Save.");
    }

    private void lnkGeminiKey_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => Ui.OpenUrl("https://aistudio.google.com/apikey");

    private void lnkOpenAiKey_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => Ui.OpenUrl("https://platform.openai.com/api-keys");

    private void btnChangePassword_Click(object? sender, EventArgs e)
    {
        var owner = FindForm()!;
        string? current = InputDialog.Ask(owner, "Change password", "Current password:", password: true);
        if (current == null) return;
        string? next = InputDialog.Ask(owner, "Change password", "New password (8+ characters, letters and numbers):", password: true);
        if (next == null) return;
        if (PasswordHasher.CheckStrength(next) is string weak) { Ui.Warn(owner, weak); return; }
        string? confirm = InputDialog.Ask(owner, "Change password", "Type the new password again:", password: true);
        if (confirm != next) { Ui.Warn(owner, "The passwords do not match."); return; }

        bool changed = false;
        if (!Ui.Try(owner, () => changed = UserRepository.ChangePassword(AppServices.CurrentUser, current, next))) return;
        if (changed) Ui.Info(owner, "Password changed.");
        else Ui.Warn(owner, "The current password is wrong.");
    }
}
