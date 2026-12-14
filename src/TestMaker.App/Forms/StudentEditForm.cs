using System.Net.Mail;
using TestMaker.Core.Data;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.App.Forms;

/// <summary>Add or correct one student's details.</summary>
public partial class StudentEditForm : Form
{
    private readonly Student _student;

    public StudentEditForm(Student student)
    {
        InitializeComponent();
        Theme.Apply(this);
        _student = student;
        Text = student.StudentId > 0 ? $"Edit student - {student.RollNo}" : "Add student";

        cboBranch.Items.AddRange(new object[] { "CSE", "IT", "CSE-AIML", "CSE-DS", "CSE-CY", "AI-DS", "ECE", "EE", "EEE", "EN", "ME", "CE", "MCA", "MBA" });
        txtRoll.Text = student.RollNo;
        txtName.Text = student.FullName;
        txtEmail.Text = student.Email;
        txtPhone.Text = student.Phone;
        cboBranch.Text = student.Branch;
        txtCgpa.Text = Ui.Fmt(student.Cgpa);
        numBacklogs.Value = Math.Min(numBacklogs.Maximum, student.ActiveBacklogs);
        txtTenth.Text = Ui.Fmt(student.TenthPercent);
        txtTwelfth.Text = Ui.Fmt(student.TwelfthPercent);
        txtYear.Text = student.PassingYear?.ToString();
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        string? error = null;
        if (txtRoll.Text.Trim().Length == 0) error = "Roll number is required.";
        else if (txtName.Text.Trim().Length == 0) error = "Name is required.";
        else if (txtEmail.Text.Trim().Length > 0 && !MailAddress.TryCreate(txtEmail.Text.Trim(), out _)) error = "Email address is not valid.";
        else if (!Ui.TryOptionalDecimal(txtCgpa.Text, out var cgpa) || cgpa is < 0 or > 10) error = "CGPA must be a number between 0 and 10 (or blank).";
        else if (!Ui.TryOptionalDecimal(txtTenth.Text, out var p10) || p10 is < 0 or > 100) error = "10th % must be between 0 and 100 (or blank).";
        else if (!Ui.TryOptionalDecimal(txtTwelfth.Text, out var p12) || p12 is < 0 or > 100) error = "12th % must be between 0 and 100 (or blank).";
        else if (!Ui.TryOptionalInt(txtYear.Text, out var year) || year is < 1990 or > 2100) error = "Passing year must be a 4-digit year (or blank).";
        else
        {
            _student.RollNo = txtRoll.Text.Trim().ToUpperInvariant();
            _student.FullName = txtName.Text.Trim();
            _student.Email = txtEmail.Text.Trim().Length > 0 ? txtEmail.Text.Trim().ToLowerInvariant() : null;
            _student.Phone = txtPhone.Text.Trim().Length > 0 ? txtPhone.Text.Trim() : null;
            _student.Branch = BranchNormalizer.Normalize(cboBranch.Text);
            _student.Cgpa = cgpa;
            _student.ActiveBacklogs = (int)numBacklogs.Value;
            _student.TenthPercent = p10;
            _student.TwelfthPercent = p12;
            _student.PassingYear = year;

            if (Ui.Try(this, () => StudentRepository.Save(_student)))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            return;
        }
        Ui.Warn(this, error);
    }
}
