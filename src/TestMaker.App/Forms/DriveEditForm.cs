using TestMaker.Core.Data;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.App.Forms;

/// <summary>Create or edit a drive. The eligible-student count updates live as criteria change.</summary>
public partial class DriveEditForm : Form
{
    private readonly Drive _drive;
    private List<Student> _students = new();

    private static readonly string[] StandardBranches =
        { "CSE", "IT", "CSE-AIML", "CSE-DS", "CSE-CY", "AI-DS", "ECE", "EE", "EEE", "EN", "ME", "CE", "MCA" };

    public DriveEditForm(Drive drive)
    {
        InitializeComponent();
        Theme.Apply(this);
        _drive = drive;
        Text = drive.DriveId > 0 ? $"Edit drive - {drive.CompanyName}" : "New placement drive";
    }

    private void DriveEditForm_Load(object? sender, EventArgs e)
    {
        Ui.Try(this, () => _students = StudentRepository.GetAll());

        var branches = StandardBranches
            .Concat(_students.Select(s => s.Branch))
            .Concat(_drive.AllowedBranchList)
            .Where(b => !string.IsNullOrWhiteSpace(b))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(b => b)
            .ToList();
        var allowed = _drive.AllowedBranchList;
        foreach (var b in branches) clbBranches.Items.Add(b, allowed.Contains(b, StringComparer.OrdinalIgnoreCase));

        txtCompany.Text = _drive.CompanyName;
        txtRole.Text = _drive.JobRole;
        dtpDate.Checked = _drive.DriveDate.HasValue;
        if (_drive.DriveDate.HasValue) dtpDate.Value = _drive.DriveDate.Value;
        txtTech.Text = _drive.TechStack;
        txtJd.Text = _drive.JobDescription;
        txtMinCgpa.Text = Ui.Fmt(_drive.MinCgpa);
        txtMaxBacklogs.Text = _drive.MaxActiveBacklogs?.ToString();
        txtMinTenth.Text = Ui.Fmt(_drive.MinTenthPercent);
        txtMinTwelfth.Text = Ui.Fmt(_drive.MinTwelfthPercent);
        txtYear.Text = _drive.PassingYear?.ToString();
        UpdatePreview();
    }

    private void Criteria_Changed(object? sender, EventArgs e) => UpdatePreview();

    private void clbBranches_ItemCheck(object? sender, ItemCheckEventArgs e) =>
        BeginInvoke(new Action(UpdatePreview));   // CheckedItems updates only after this event

    /// <summary>Reads the form into a Drive. Returns an error message, or null when valid.</summary>
    private string? ReadInto(Drive d)
    {
        if (!Ui.TryOptionalDecimal(txtMinCgpa.Text, out var cgpa) || cgpa is < 0 or > 10) return "Minimum CGPA must be between 0 and 10 (or blank).";
        if (!Ui.TryOptionalInt(txtMaxBacklogs.Text, out var bl) || bl < 0) return "Max active backlogs must be 0 or more (or blank).";
        if (!Ui.TryOptionalDecimal(txtMinTenth.Text, out var p10) || p10 is < 0 or > 100) return "Minimum 10th % must be between 0 and 100 (or blank).";
        if (!Ui.TryOptionalDecimal(txtMinTwelfth.Text, out var p12) || p12 is < 0 or > 100) return "Minimum 12th % must be between 0 and 100 (or blank).";
        if (!Ui.TryOptionalInt(txtYear.Text, out var year) || year is < 1990 or > 2100) return "Passing year must be a 4-digit year (or blank).";

        d.CompanyName = txtCompany.Text.Trim();
        d.JobRole = NullIfEmpty(txtRole.Text);
        d.DriveDate = dtpDate.Checked ? dtpDate.Value.Date : null;
        d.TechStack = NullIfEmpty(txtTech.Text);
        d.JobDescription = NullIfEmpty(txtJd.Text);
        d.MinCgpa = cgpa;
        d.MaxActiveBacklogs = bl;
        d.MinTenthPercent = p10;
        d.MinTwelfthPercent = p12;
        d.PassingYear = year;
        var checkedBranches = clbBranches.CheckedItems.Cast<object>().Select(o => o.ToString()!).ToList();
        d.AllowedBranches = checkedBranches.Count > 0 ? string.Join(",", checkedBranches) : null;
        return null;
    }

    private static string? NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private void UpdatePreview()
    {
        var probe = new Drive { CompanyName = "probe" };
        string? error = ReadInto(probe);
        if (error != null)
        {
            Ui.SetStatus(lblPreview, error, ok: false);
            return;
        }
        int eligible = EligibilityFilter.Shortlist(_students, probe).Count;
        lblPreview.ForeColor = Theme.Accent;
        lblPreview.Text = $"{eligible} of {_students.Count} students meet these criteria.";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (txtCompany.Text.Trim().Length == 0) { Ui.Warn(this, "Company name is required."); return; }
        string? error = ReadInto(_drive);
        if (error != null) { Ui.Warn(this, error); return; }
        if (Ui.Try(this, () => DriveRepository.Save(_drive)))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
