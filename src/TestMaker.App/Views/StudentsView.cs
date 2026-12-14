using TestMaker.App.Forms;
using TestMaker.Core.Data;
using TestMaker.Core.Models;

namespace TestMaker.App.Views;

/// <summary>Student list with search, import from CSV/Excel, add/edit/delete and export.</summary>
public partial class StudentsView : UserControl, IRefreshable
{
    private List<Student> _students = new();

    public StudentsView()
    {
        InitializeComponent();
        Theme.Apply(this);
        grid.AutoGenerateColumns = false;
    }

    public void RefreshData()
    {
        _students = StudentRepository.GetAll(txtSearch.Text);
        grid.DataSource = _students;
        lblCount.Text = $"{_students.Count} student(s)" + (txtSearch.Text.Trim().Length > 0 ? " match the search" : "");
    }

    private void searchTimer_Tick(object? sender, EventArgs e)
    {
        searchTimer.Stop();
        Ui.Try(FindForm(), RefreshData);
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        // Wait until the user pauses typing before querying the database
        searchTimer.Stop();
        searchTimer.Start();
    }

    private List<Student> SelectedStudents() =>
        grid.SelectedRows.Cast<DataGridViewRow>().Select(r => r.DataBoundItem).OfType<Student>().ToList();

    private void btnImport_Click(object? sender, EventArgs e)
    {
        using var dlg = new ImportForm();
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new StudentEditForm(new Student());
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void btnEdit_Click(object? sender, EventArgs e)
    {
        var s = SelectedStudents().FirstOrDefault();
        if (s == null) { Ui.Info(FindForm(), "Select a student first."); return; }
        using var dlg = new StudentEditForm(s);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEdit_Click(sender, e);
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var selected = SelectedStudents();
        if (selected.Count == 0) { Ui.Info(FindForm(), "Select one or more students first."); return; }
        if (!Ui.Confirm(FindForm(), $"Delete {selected.Count} student(s)? They will also be removed from shortlists and seat allocations.")) return;
        if (Ui.Try(FindForm(), () => StudentRepository.Delete(selected.Select(s => s.StudentId)))) Ui.Try(FindForm(), RefreshData);
    }

    private void btnExport_Click(object? sender, EventArgs e) =>
        Ui.ExportGrid(FindForm()!, grid, "Students", "Students");
}
