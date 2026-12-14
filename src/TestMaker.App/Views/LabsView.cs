using TestMaker.App.Forms;
using TestMaker.Core.Data;
using TestMaker.Core.Models;

namespace TestMaker.App.Views;

/// <summary>Labs (left) and the PCs of the selected lab (right), including maintenance status.</summary>
public partial class LabsView : UserControl, IRefreshable
{
    public LabsView()
    {
        InitializeComponent();
        Theme.Apply(this);
        gridLabs.AutoGenerateColumns = false;
        gridPcs.AutoGenerateColumns = false;
    }

    private Lab? SelectedLab => gridLabs.CurrentRow?.DataBoundItem as Lab;

    private List<Pc> SelectedPcs() =>
        gridPcs.SelectedRows.Cast<DataGridViewRow>().Select(r => r.DataBoundItem).OfType<Pc>().ToList();

    public void RefreshData()
    {
        int? keep = SelectedLab?.LabId;
        var labs = LabRepository.GetAll();
        gridLabs.DataSource = labs;
        if (keep.HasValue)
            foreach (DataGridViewRow row in gridLabs.Rows)
                if (row.DataBoundItem is Lab l && l.LabId == keep) { gridLabs.CurrentCell = row.Cells[0]; break; }

        lblLabSummary.Text = $"{labs.Count} lab(s), {labs.Sum(l => l.AvailablePcs)} of {labs.Sum(l => l.TotalPcs)} PCs available";
        LoadPcs();
    }

    private void gridLabs_SelectionChanged(object? sender, EventArgs e) => Ui.Try(FindForm(), LoadPcs);

    private void LoadPcs()
    {
        var lab = SelectedLab;
        btnEditLab.Enabled = btnDeleteLab.Enabled = btnAddPc.Enabled = btnDeletePc.Enabled =
            btnMaintenance.Enabled = btnAvailable.Enabled = lab != null;
        lblPcsTitle.Text = lab == null ? "PCs" : $"PCs in {lab.LabName}";
        gridPcs.DataSource = lab == null ? null : LabRepository.GetPcs(new[] { lab.LabId });
    }

    /// <summary>Shows PCs under maintenance in red so they stand out.</summary>
    private void gridPcs_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null) return;
        if (gridPcs.Rows[e.RowIndex].DataBoundItem is Pc pc)
            e.CellStyle.ForeColor = pc.IsUnderMaintenance ? Theme.Danger : Theme.Navy;
    }

    private void btnAddLab_Click(object? sender, EventArgs e)
    {
        using var dlg = new LabEditForm(null);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void btnEditLab_Click(object? sender, EventArgs e)
    {
        if (SelectedLab is not Lab lab) return;
        using var dlg = new LabEditForm(lab);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK) Ui.Try(FindForm(), RefreshData);
    }

    private void gridLabs_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) btnEditLab_Click(sender, e);
    }

    private void btnDeleteLab_Click(object? sender, EventArgs e)
    {
        if (SelectedLab is not Lab lab) return;
        int used = 0;
        if (!Ui.Try(FindForm(), () => used = LabRepository.AllocationsUsingLab(lab.LabId))) return;
        string extra = used > 0 ? $"\n\n{used} allocated seat(s) in this lab will also be removed; re-run allocation for those drives." : "";
        if (!Ui.Confirm(FindForm(), $"Delete {lab.LabName} and all its PCs?{extra}")) return;
        if (Ui.Try(FindForm(), () => LabRepository.DeleteLab(lab.LabId))) Ui.Try(FindForm(), RefreshData);
    }

    private void btnAddPc_Click(object? sender, EventArgs e)
    {
        if (SelectedLab is not Lab lab) return;
        string? label = InputDialog.Ask(FindForm()!, "Add PC", $"Label for the new PC in {lab.LabName}:", "PC" + (lab.TotalPcs + 1).ToString("00"));
        if (string.IsNullOrWhiteSpace(label)) return;
        if (Ui.Try(FindForm(), () => LabRepository.AddPc(lab.LabId, label))) Ui.Try(FindForm(), RefreshData);
    }

    private void btnDeletePc_Click(object? sender, EventArgs e)
    {
        var pcs = SelectedPcs();
        if (pcs.Count == 0) { Ui.Info(FindForm(), "Select PCs first."); return; }
        if (!Ui.Confirm(FindForm(), $"Delete {pcs.Count} PC(s)?")) return;
        int blocked = 0;
        Ui.Try(FindForm(), () =>
        {
            foreach (var pc in pcs)
                if (!LabRepository.DeletePc(pc.PcId)) blocked++;
        });
        if (blocked > 0)
            Ui.Warn(FindForm(), $"{blocked} PC(s) have seats allocated and were not deleted. Mark them under maintenance instead, or clear those allocations first.");
        Ui.Try(FindForm(), RefreshData);
    }

    private void btnMaintenance_Click(object? sender, EventArgs e) => SetMaintenance(true);
    private void btnAvailable_Click(object? sender, EventArgs e) => SetMaintenance(false);

    private void SetMaintenance(bool underMaintenance)
    {
        var pcs = SelectedPcs();
        if (pcs.Count == 0) { Ui.Info(FindForm(), "Select PCs first (Ctrl+click for several)."); return; }

        string? notes = null;
        if (underMaintenance)
        {
            notes = InputDialog.Ask(FindForm()!, "Under maintenance", "What is wrong? (optional, e.g. 'keyboard broken')", "");
            if (notes == null) return;   // cancelled
        }
        Ui.Try(FindForm(), () =>
        {
            foreach (var pc in pcs) LabRepository.SetMaintenance(pc.PcId, underMaintenance, underMaintenance ? notes : null);
        });
        if (underMaintenance)
            Ui.Info(FindForm(), "Marked under maintenance. New allocations will skip these PCs. If a drive was already allocated, run its allocation again.");
        Ui.Try(FindForm(), RefreshData);
    }
}
