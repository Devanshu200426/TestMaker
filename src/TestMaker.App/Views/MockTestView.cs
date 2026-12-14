using System.ComponentModel;
using TestMaker.Core.AI;
using TestMaker.Core.Data;
using TestMaker.Core.Export;
using TestMaker.Core.Models;

namespace TestMaker.App.Views;

/// <summary>
/// AI feature 1: company-specific mock tests.
/// Generate with AI -> review and edit every question in the grid -> save to the question bank ->
/// export to Word or print / save as PDF.
/// </summary>
public partial class MockTestView : UserControl, IRefreshable
{
    private BindingList<Question> _questions = new();
    private CancellationTokenSource? _cts;

    public MockTestView()
    {
        InitializeComponent();
        Theme.Apply(this);
        cboDifficulty.Items.AddRange(new object[] { "Mixed", "Easy", "Medium", "Hard" });
        cboDifficulty.SelectedIndex = 0;
        colAnswer.Items.AddRange("A", "B", "C", "D");
        grid.AutoGenerateColumns = false;
        grid.DataSource = _questions;
        UpdateCount();
    }

    private Drive? SelectedDrive => cboDrive.SelectedItem as Drive;

    public void RefreshData()
    {
        int? keep = SelectedDrive?.DriveId;
        var drives = DriveRepository.GetAll();
        cboDrive.Items.Clear();
        cboDrive.Items.AddRange(drives.Cast<object>().ToArray());
        var match = drives.FirstOrDefault(d => d.DriveId == keep) ?? drives.FirstOrDefault();
        if (match != null) cboDrive.SelectedItem = match;
        lblProvider.Text = $"AI: {AppServices.Settings.AiProvider} ({(AppServices.Settings.IsOpenAi ? AppServices.Settings.OpenAiModel : AppServices.Settings.GeminiModel)})";
    }

    private void SetQuestions(IEnumerable<Question> questions)
    {
        _questions = new BindingList<Question>(questions.ToList());
        _questions.ListChanged += (_, _) => UpdateCount();
        grid.DataSource = _questions;
        UpdateCount();
    }

    private void UpdateCount()
    {
        int unsaved = _questions.Count(q => q.QuestionId == 0);
        lblCount.Text = $"{_questions.Count} question(s)" + (unsaved > 0 ? $", {unsaved} not saved yet" : "");
    }

    private bool ConfirmDiscardUnsaved() =>
        _questions.All(q => q.QuestionId > 0) ||
        Ui.Confirm(FindForm(), "The current list has questions that are not saved to the bank. Replace them?");

    private async void btnGenerate_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) { Ui.Info(FindForm(), "Create a drive first (Drives & Shortlist) so the AI knows the company and role."); return; }
        if (!ConfirmDiscardUnsaved()) return;

        var request = new MockTestRequest
        {
            CompanyName = d.CompanyName,
            JobRole = d.JobRole,
            TechStack = d.TechStack,
            JobDescription = d.JobDescription,
            QuestionCount = (int)numCount.Value,
            Difficulty = cboDifficulty.Text,
            AptitudePercent = (int)numAptitude.Value,
            ExtraInstructions = txtExtra.Text
        };

        _cts = new CancellationTokenSource();
        btnCancelGen.Visible = true;
        List<Question>? result = null;
        await Ui.RunAsync(this, lblStatus, $"Generating {request.QuestionCount} questions for {d.CompanyName}... (this can take up to a minute)", async () =>
        {
            var generator = new MockTestGenerator(AppServices.CreateLlm());
            result = await generator.GenerateAsync(request, _cts.Token);
        }, btnGenerate, btnSave, btnLoad);
        btnCancelGen.Visible = false;
        _cts.Dispose();
        _cts = null;

        if (result == null) return;
        foreach (var q in result) q.DriveId = d.DriveId;
        SetQuestions(result);
        string note = result.Count < request.QuestionCount ? $" ({request.QuestionCount - result.Count} invalid item(s) were dropped)" : "";
        Ui.SetStatus(lblStatus, $"{result.Count} questions generated{note}. Review and correct them, then click 'Save to bank'.");
    }

    private void btnCancelGen_Click(object? sender, EventArgs e) => _cts?.Cancel();

    private void btnLoad_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        if (!ConfirmDiscardUnsaved()) return;
        List<Question> saved = new();
        if (!Ui.Try(FindForm(), () => saved = QuestionRepository.GetForCompany(d.CompanyName))) return;
        SetQuestions(saved);
        Ui.SetStatus(lblStatus, saved.Count == 0 ? $"No saved questions for {d.CompanyName} yet." : $"Loaded {saved.Count} saved question(s) for {d.CompanyName}.", saved.Count > 0);
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        grid.EndEdit();
        if (_questions.Count == 0) return;

        // Every question must be complete before it goes into the bank
        for (int i = 0; i < _questions.Count; i++)
        {
            if (_questions[i].Validate() is string error)
            {
                grid.ClearSelection();
                grid.Rows[i].Selected = true;
                grid.FirstDisplayedScrollingRowIndex = i;
                Ui.Warn(FindForm(), $"Question {i + 1}: {error}");
                return;
            }
        }

        var d = SelectedDrive;
        foreach (var q in _questions)
        {
            if (string.IsNullOrWhiteSpace(q.CompanyName)) q.CompanyName = d?.CompanyName ?? "General";
            q.DriveId ??= d?.DriveId;
        }

        int n = 0;
        if (!Ui.Try(FindForm(), () => n = QuestionRepository.SaveAll(_questions))) return;
        grid.Refresh();
        UpdateCount();
        Ui.SetStatus(lblStatus, $"Saved {n} question(s) to the question bank.");
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        _questions.Add(new Question { CompanyName = SelectedDrive?.CompanyName ?? "", DriveId = SelectedDrive?.DriveId, Topic = "General", Difficulty = "Medium" });
        grid.CurrentCell = grid.Rows[_questions.Count - 1].Cells[colQuestion.Index];
        grid.BeginEdit(true);
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var selected = grid.SelectedRows.Cast<DataGridViewRow>().Select(r => r.DataBoundItem).OfType<Question>().ToList();
        if (selected.Count == 0 && grid.CurrentRow?.DataBoundItem is Question current) selected.Add(current);
        if (selected.Count == 0) return;

        var savedIds = selected.Where(q => q.QuestionId > 0).Select(q => q.QuestionId).ToList();
        if (!Ui.Confirm(FindForm(), $"Delete {selected.Count} question(s)?" + (savedIds.Count > 0 ? $" {savedIds.Count} will also be removed from the question bank." : ""))) return;
        if (savedIds.Count > 0 && !Ui.Try(FindForm(), () => QuestionRepository.Delete(savedIds))) return;
        foreach (var q in selected) _questions.Remove(q);
    }

    private string TestTitle => $"{SelectedDrive?.CompanyName ?? "Placement"} Mock Test";
    private string TestSubtitle =>
        string.Join("  |  ", new[] { SelectedDrive?.JobRole, AppServices.Settings.InstituteName, DateTime.Today.ToString("dd MMM yyyy") }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

    private bool HasQuestions()
    {
        grid.EndEdit();
        if (_questions.Count > 0) return true;
        Ui.Info(FindForm(), "Generate or load some questions first.");
        return false;
    }

    private void btnWord_Click(object? sender, EventArgs e)
    {
        if (!HasQuestions()) return;
        using var dlg = new SaveFileDialog { Filter = "Word document (*.docx)|*.docx", FileName = Ui.SafeFileName(TestTitle) };
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;
        try
        {
            DocxExporter.WriteMockTest(dlg.FileName, TestTitle, TestSubtitle, _questions.ToList(), chkAnswerKey.Checked);
            if (Ui.Confirm(FindForm(), "Word file saved. Open it now?")) Ui.OpenFile(dlg.FileName);
        }
        catch (IOException ex)
        {
            Ui.Warn(FindForm(), "Could not save the file. Is it open in Word?\n\n" + ex.Message);
        }
    }

    private void btnPrint_Click(object? sender, EventArgs e)
    {
        if (!HasQuestions()) return;
        using var printer = new MockTestPrinter(TestTitle, TestSubtitle, _questions.ToList(), chkAnswerKey.Checked);
        printer.Print(FindForm()!);
    }

    private void btnPreview_Click(object? sender, EventArgs e)
    {
        if (!HasQuestions()) return;
        using var printer = new MockTestPrinter(TestTitle, TestSubtitle, _questions.ToList(), chkAnswerKey.Checked);
        printer.Preview(FindForm()!);
    }

    private void grid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        // e.g. an answer value outside A-D coming from old data: ignore instead of showing a dialog
        e.ThrowException = false;
    }
}
