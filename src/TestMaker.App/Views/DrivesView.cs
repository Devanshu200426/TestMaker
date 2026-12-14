using TestMaker.App.Forms;
using TestMaker.Core.Data;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.App.Views;

/// <summary>Placement drives (left) and the selected drive's shortlist (right).</summary>
public partial class DrivesView : UserControl, IRefreshable
{
    private List<Drive> _drives = new();

    public DrivesView()
    {
        InitializeComponent();
        Theme.Apply(this);
        gridDrives.AutoGenerateColumns = false;
        gridShortlist.AutoGenerateColumns = false;
    }

    private Drive? SelectedDrive => gridDrives.CurrentRow?.DataBoundItem as Drive;

    public void RefreshData()
    {
        int? keep = SelectedDrive?.DriveId;
        _drives = DriveRepository.GetAll();
        gridDrives.DataSource = _drives;
        if (keep.HasValue)
        {
            foreach (DataGridViewRow row in gridDrives.Rows)
                if (row.DataBoundItem is Drive d && d.DriveId == keep)
                {
                    gridDrives.CurrentCell = row.Cells[0];
                    break;
                }
        }
        LoadShortlist();
    }

    private void gridDrives_SelectionChanged(object? sender, EventArgs e) => Ui.Try(FindForm(), LoadShortlist);

    private void LoadShortlist()
    {
        var d = SelectedDrive;
        bool has = d != null;
        btnShortlist.Enabled = btnRemove.Enabled = btnExportShortlist.Enabled = btnEditDrive.Enabled = btnDeleteDrive.Enabled = has;
        if (d == null)
        {
            lblDriveName.Text = _drives.Count == 0 ? "No drives yet - click 'New drive'." : "Select a drive";
            lblCriteria.Text = "";
            lblShortlistInfo.Text = "";
            gridShortlist.DataSource = null;
            return;
        }

        lblDriveName.Text = d.ToString() + (d.DriveDate.HasValue ? $"   ({d.DriveDate:dd MMM yyyy})" : "");
        lblCriteria.Text = "Criteria: " + d.CriteriaSummary;
        var list = DriveRepository.GetShortlist(d.DriveId);
        gridShortlist.DataSource = list;
        lblShortlistInfo.ForeColor = Theme.Navy;
        lblShortlistInfo.Text = list.Count == 0
            ? "No shortlist yet. Click 'Generate shortlist' to apply the criteria to all students."
            : $"{list.Count} student(s) shortlisted.";
    }

    private void btnNew_Click(object? sender, EventArgs e)
    {
        using var dlg = new DriveEditForm(new Drive());
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void btnEditDrive_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        using var dlg = new DriveEditForm(d);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void gridDrives_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEditDrive_Click(sender, e);
    }

    private void btnDeleteDrive_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        if (!Ui.Confirm(FindForm(), $"Delete the drive '{d}'?\n\nIts shortlist, time slots, seat allocation and email template are deleted too. Saved mock-test questions are kept.")) return;
        if (Ui.Try(FindForm(), () => DriveRepository.Delete(d.DriveId))) Ui.Try(FindForm(), RefreshData);
    }

    private void btnShortlist_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;

        if (AllocationRepository.GetDetails(d.DriveId).Count > 0 &&
            !Ui.Confirm(FindForm(), "This drive already has a seat allocation. Re-generating the shortlist clears it, and you will need to allocate again. Continue?"))
            return;

        Ui.Try(FindForm(), () =>
        {
            var all = StudentRepository.GetAll();
            var eligible = EligibilityFilter.Shortlist(all, d);
            DriveRepository.SaveShortlist(d.DriveId, eligible.Select(s => s.StudentId));
            LoadShortlist();

            var rejected = EligibilityFilter.RejectionSummary(all, d);
            string why = rejected.Count == 0 ? "" :
                "   |   Not eligible: " + string.Join(", ", rejected.OrderByDescending(kv => kv.Value).Select(kv => $"{kv.Key} {kv.Value}"));
            Ui.SetStatus(lblShortlistInfo, $"{eligible.Count} of {all.Count} students are eligible.{why}");
        });
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is not Drive d) return;
        var ids = gridShortlist.SelectedRows.Cast<DataGridViewRow>().Select(r => r.DataBoundItem).OfType<Student>().Select(s => s.StudentId).ToList();
        if (ids.Count == 0) { Ui.Info(FindForm(), "Select students in the shortlist first."); return; }
        if (!Ui.Confirm(FindForm(), $"Remove {ids.Count} student(s) from this shortlist (and their seats, if allocated)?")) return;
        if (Ui.Try(FindForm(), () => DriveRepository.RemoveFromShortlist(d.DriveId, ids))) Ui.Try(FindForm(), LoadShortlist);
    }

    private void btnExportShortlist_Click(object? sender, EventArgs e)
    {
        if (SelectedDrive is Drive d) Ui.ExportGrid(FindForm()!, gridShortlist, $"Shortlist - {d.CompanyName}", "Shortlist");
    }
}
