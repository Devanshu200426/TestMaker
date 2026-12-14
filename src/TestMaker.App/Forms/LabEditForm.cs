using TestMaker.Core.Data;
using TestMaker.Core.Models;

namespace TestMaker.App.Forms;

/// <summary>Add a lab (with N PCs created automatically) or edit an existing lab's details.</summary>
public partial class LabEditForm : Form
{
    private readonly Lab? _lab;

    public LabEditForm(Lab? lab)
    {
        InitializeComponent();
        Theme.Apply(this);
        _lab = lab;

        if (lab != null)
        {
            Text = $"Edit {lab.LabName}";
            txtName.Text = lab.LabName;
            txtBuilding.Text = lab.Building;
            chkActive.Checked = lab.IsActive;
            // PC count and labels are managed on the PCs list for an existing lab
            lblPcCount.Visible = numPcCount.Visible = lblPrefix.Visible = txtPrefix.Visible = false;
        }
        else
        {
            Text = "Add lab";
            chkActive.Visible = false;
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        if (name.Length == 0) { Ui.Warn(this, "Lab name is required."); return; }
        string? building = txtBuilding.Text.Trim().Length > 0 ? txtBuilding.Text.Trim() : null;

        bool ok = _lab == null
            ? Ui.Try(this, () => LabRepository.CreateLab(name, building, (int)numPcCount.Value, txtPrefix.Text.Trim()))
            : Ui.Try(this, () =>
            {
                _lab.LabName = name;
                _lab.Building = building;
                _lab.IsActive = chkActive.Checked;
                LabRepository.UpdateLab(_lab);
            });

        if (ok)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
