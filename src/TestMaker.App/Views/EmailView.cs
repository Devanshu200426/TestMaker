using TestMaker.Core.AI;
using TestMaker.Core.Data;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.App.Views;

/// <summary>
/// AI feature 3: personalised schedule emails.
/// The AI drafts ONE template with placeholders; the app fills in each student's lab, PC and time
/// locally, so no student's personal data is ever sent to the AI.
/// </summary>
public partial class EmailView : UserControl, IRefreshable
{
    private List<AllocationDetail> _plan = new();
    private bool _loading;

    public EmailView()
    {
        InitializeComponent();
        Theme.Apply(this);
        cboTone.Items.AddRange(new object[] { "Formal", "Friendly", "Brief" });
        cboTone.SelectedIndex = 0;
        lblPlaceholders.Text = "Placeholders: " + string.Join("  ", EmailComposer.Placeholders);
        gridStudents.AutoGenerateColumns = false;
    }

    private Drive? SelectedDrive => cboDrive.SelectedItem as Drive;

    private EmailTemplate CurrentTemplate => new() { Subject = txtSubject.Text, Body = txtBody.Text };

    public void RefreshData()
    {
        _loading = true;
        int? keep = SelectedDrive?.DriveId;
        var drives = DriveRepository.GetAll();
        cboDrive.Items.Clear();
        cboDrive.Items.AddRange(drives.Cast<object>().ToArray());
        var match = drives.FirstOrDefault(d => d.DriveId == keep) ?? drives.FirstOrDefault();
        if (match != null) cboDrive.SelectedItem = match;
        _loading = false;
        LoadDrive();
    }

    private void cboDrive_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_loading) Ui.Try(FindForm(), LoadDrive);
    }

    private void LoadDrive()
    {
        var d = SelectedDrive;
        if (d == null)
        {
            _plan = new();
            gridStudents.DataSource = null;
            lblInfo.Text = "Create a drive and allocate seats first.";
            return;
        }

        _plan = AllocationRepository.GetDetails(d.DriveId);
        gridStudents.DataSource = _plan;
        int noEmail = _plan.Count(p => string.IsNullOrWhiteSpace(p.Email));
        lblInfo.ForeColor = _plan.Count == 0 ? Theme.Danger : Theme.TextMuted;
        lblInfo.Text = _plan.Count == 0
            ? "No seats allocated for this drive yet - run Seat Allocation first."
            : $"{_plan.Count} allocated student(s)" + (noEmail > 0 ? $", {noEmail} without an email address" : "");

        var saved = EmailTemplateRepository.Get(d.DriveId) ?? EmailComposer.DefaultTemplate;
        _loading = true;
        txtSubject.Text = saved.Subject;
        txtBody.Text = saved.Body;
        _loading = false;
        lblTemplateStatus.Text = "";
        UpdatePreview();
    }

    private void Template_TextChanged(object? sender, EventArgs e)
    {
        if (_loading) return;
        lblTemplateStatus.ForeColor = Theme.TextMuted;
        lblTemplateStatus.Text = "Unsaved changes";
        UpdatePreview();
    }

    private void gridStudents_SelectionChanged(object? sender, EventArgs e) => UpdatePreview();

    private EmailDraft? SelectedDraft()
    {
        if (SelectedDrive is not Drive d) return null;
        var detail = gridStudents.CurrentRow?.DataBoundItem as AllocationDetail ?? _plan.FirstOrDefault();
        return detail == null ? null : EmailComposer.Compose(CurrentTemplate, detail, d, AppServices.Settings.EmailSignature);
    }

    private void UpdatePreview()
    {
        var draft = SelectedDraft();
        txtPreview.Text = draft == null
            ? "(Preview appears here once seats are allocated.)"
            : $"To: {draft.To ?? "(no email address)"}\r\nSubject: {draft.Subject}\r\n\r\n{draft.Body}";
    }

    /// <summary>Warns about typos in placeholders and missing seat details. Returns false if the user wants to fix them.</summary>
    private bool TemplateLooksRight()
    {
        var t = CurrentTemplate;
        var unknown = EmailComposer.UnknownPlaceholders(t);
        var missing = EmailComposer.MissingRequired(t);
        if (unknown.Count == 0 && missing.Count == 0) return true;

        string msg = "";
        if (unknown.Count > 0) msg += $"Unknown placeholder(s): {string.Join(", ", unknown)} - they will appear as typed.\n";
        if (missing.Count > 0) msg += $"The email does not include {string.Join(", ", missing)}, so students may not know where to go.\n";
        return Ui.Confirm(FindForm(), msg + "\nContinue anyway?");
    }

    private async void btnAiDraft_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        EmailTemplate? t = null;
        await Ui.RunAsync(this, lblTemplateStatus, "Drafting with AI (only company, role and tech stack are sent)...", async () =>
        {
            var generator = new EmailTemplateGenerator(AppServices.CreateLlm());
            t = await generator.GenerateAsync(d, cboTone.Text, txtInstructions.Text);
        }, btnAiDraft, btnDefault, btnSaveTemplate);
        if (t == null) return;

        txtSubject.Text = t.Subject;
        txtBody.Text = t.Body;
        var missing = EmailComposer.MissingRequired(t);
        Ui.SetStatus(lblTemplateStatus,
            missing.Count == 0 ? "AI draft ready - review it, then Save template." : $"AI draft is missing {string.Join(", ", missing)} - please add them.",
            ok: missing.Count == 0);
    }

    private void btnDefault_Click(object? sender, EventArgs e)
    {
        var t = EmailComposer.DefaultTemplate;
        txtSubject.Text = t.Subject;
        txtBody.Text = t.Body;
    }

    private void btnSaveTemplate_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        if (!TemplateLooksRight()) return;
        if (Ui.Try(FindForm(), () => EmailTemplateRepository.Save(d.DriveId, CurrentTemplate)))
            Ui.SetStatus(lblTemplateStatus, "Template saved for this drive.");
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d || _plan.Count == 0) { Ui.Info(FindForm(), "No allocated students to email for this drive."); return; }
        if (!TemplateLooksRight()) return;

        var drafts = _plan.Select(p => EmailComposer.Compose(CurrentTemplate, p, d, AppServices.Settings.EmailSignature)).ToList();
        var rows = drafts.Select(m => (IReadOnlyList<object?>)new object?[] { m.To, m.StudentName, m.RollNo, m.Subject, m.Body }).ToList();
        // Columns match a typical mail-merge sheet (Gmail/Outlook mail merge add-ins, YAMM, etc.)
        Ui.ExportRows(FindForm()!, $"Emails - {d.CompanyName}", "Emails", new[] { "Email", "Name", "Roll No", "Subject", "Body" }, rows);
    }

    private void btnCopy_Click(object? sender, EventArgs e)
    {
        var draft = SelectedDraft();
        if (draft == null) return;
        Clipboard.SetText($"{draft.Subject}\r\n\r\n{draft.Body}");
        Ui.SetStatus(lblTemplateStatus, $"Copied the email for {draft.StudentName}.");
    }

    private void btnOpenMail_Click(object? sender, EventArgs e)
    {
        var draft = SelectedDraft();
        if (draft == null) return;
        if (string.IsNullOrWhiteSpace(draft.To)) { Ui.Info(FindForm(), "This student has no email address."); return; }

        string url = $"mailto:{draft.To}?subject={Uri.EscapeDataString(draft.Subject)}&body={Uri.EscapeDataString(draft.Body)}";
        if (url.Length > 2000) { Ui.Info(FindForm(), "This email is too long to open in the mail app directly. Use Copy instead."); return; }
        Ui.OpenUrl(url);
    }
}
