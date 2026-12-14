#nullable disable
namespace TestMaker.App.Views
{
    partial class LabsView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            split = new SplitContainer();
            gridLabs = new DataGridView();
            colLabName = new DataGridViewTextBoxColumn();
            colBuilding = new DataGridViewTextBoxColumn();
            colActive = new DataGridViewCheckBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colAvailable = new DataGridViewTextBoxColumn();
            lblLabSummary = new Label();
            flpLabButtons = new FlowLayoutPanel();
            btnAddLab = new Button();
            btnEditLab = new Button();
            btnDeleteLab = new Button();
            gridPcs = new DataGridView();
            colPcLabel = new DataGridViewTextBoxColumn();
            colMaint = new DataGridViewCheckBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            flpPcButtons = new FlowLayoutPanel();
            btnAddPc = new Button();
            btnDeletePc = new Button();
            btnMaintenance = new Button();
            btnAvailable = new Button();
            lblPcsTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridLabs).BeginInit();
            flpLabButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPcs).BeginInit();
            flpPcButtons.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1000, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Labs & PCs";
            lblTitle.UseMnemonic = false;
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(1000, 30);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Register computer labs and their PCs. PCs marked under maintenance are never allocated.";
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.Name = "split";
            split.Panel1.Controls.Add(gridLabs);
            split.Panel1.Controls.Add(lblLabSummary);
            split.Panel1.Controls.Add(flpLabButtons);
            split.Panel1.Padding = new Padding(0, 0, 10, 0);
            split.Panel2.Controls.Add(gridPcs);
            split.Panel2.Controls.Add(flpPcButtons);
            split.Panel2.Controls.Add(lblPcsTitle);
            split.Panel2.Padding = new Padding(10, 0, 0, 0);
            split.Size = new System.Drawing.Size(1000, 560);
            split.SplitterDistance = 500;
            //
            // flpLabButtons
            //
            flpLabButtons.AutoSize = true;
            flpLabButtons.Controls.Add(btnAddLab);
            flpLabButtons.Controls.Add(btnEditLab);
            flpLabButtons.Controls.Add(btnDeleteLab);
            flpLabButtons.Dock = DockStyle.Top;
            flpLabButtons.Name = "flpLabButtons";
            flpLabButtons.Padding = new Padding(0, 4, 0, 4);
            btnAddLab.Name = "btnAddLab";
            btnAddLab.Size = new System.Drawing.Size(100, 34);
            btnAddLab.Tag = "primary";
            btnAddLab.Text = "Add lab";
            btnAddLab.Click += btnAddLab_Click;
            btnEditLab.Name = "btnEditLab";
            btnEditLab.Size = new System.Drawing.Size(80, 34);
            btnEditLab.Text = "Edit";
            btnEditLab.Click += btnEditLab_Click;
            btnDeleteLab.Name = "btnDeleteLab";
            btnDeleteLab.Size = new System.Drawing.Size(80, 34);
            btnDeleteLab.Tag = "danger";
            btnDeleteLab.Text = "Delete";
            btnDeleteLab.Click += btnDeleteLab_Click;
            //
            // lblLabSummary
            //
            lblLabSummary.Dock = DockStyle.Top;
            lblLabSummary.Name = "lblLabSummary";
            lblLabSummary.Size = new System.Drawing.Size(490, 26);
            lblLabSummary.Tag = "muted";
            lblLabSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // gridLabs
            //
            gridLabs.AllowUserToAddRows = false;
            gridLabs.AllowUserToDeleteRows = false;
            gridLabs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridLabs.Columns.AddRange(new DataGridViewColumn[] { colLabName, colBuilding, colActive, colTotal, colAvailable });
            gridLabs.Dock = DockStyle.Fill;
            gridLabs.MultiSelect = false;
            gridLabs.Name = "gridLabs";
            gridLabs.ReadOnly = true;
            gridLabs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridLabs.CellDoubleClick += gridLabs_CellDoubleClick;
            gridLabs.SelectionChanged += gridLabs_SelectionChanged;
            colLabName.DataPropertyName = "LabName";
            colLabName.HeaderText = "Lab";
            colLabName.Name = "colLabName";
            colBuilding.DataPropertyName = "Building";
            colBuilding.HeaderText = "Building / floor";
            colBuilding.Name = "colBuilding";
            colActive.DataPropertyName = "IsActive";
            colActive.FillWeight = 50F;
            colActive.HeaderText = "Active";
            colActive.Name = "colActive";
            colTotal.DataPropertyName = "TotalPcs";
            colTotal.FillWeight = 50F;
            colTotal.HeaderText = "PCs";
            colTotal.Name = "colTotal";
            colAvailable.DataPropertyName = "AvailablePcs";
            colAvailable.FillWeight = 60F;
            colAvailable.HeaderText = "Available";
            colAvailable.Name = "colAvailable";
            //
            // lblPcsTitle
            //
            lblPcsTitle.Dock = DockStyle.Top;
            lblPcsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            lblPcsTitle.Name = "lblPcsTitle";
            lblPcsTitle.Size = new System.Drawing.Size(480, 30);
            lblPcsTitle.Text = "PCs";
            //
            // flpPcButtons
            //
            flpPcButtons.AutoSize = true;
            flpPcButtons.Controls.Add(btnAddPc);
            flpPcButtons.Controls.Add(btnDeletePc);
            flpPcButtons.Controls.Add(btnMaintenance);
            flpPcButtons.Controls.Add(btnAvailable);
            flpPcButtons.Dock = DockStyle.Top;
            flpPcButtons.Name = "flpPcButtons";
            flpPcButtons.Padding = new Padding(0, 0, 0, 4);
            btnAddPc.Name = "btnAddPc";
            btnAddPc.Size = new System.Drawing.Size(80, 34);
            btnAddPc.Text = "Add PC";
            btnAddPc.Click += btnAddPc_Click;
            btnDeletePc.Name = "btnDeletePc";
            btnDeletePc.Size = new System.Drawing.Size(80, 34);
            btnDeletePc.Tag = "danger";
            btnDeletePc.Text = "Delete";
            btnDeletePc.Click += btnDeletePc_Click;
            btnMaintenance.Name = "btnMaintenance";
            btnMaintenance.Size = new System.Drawing.Size(150, 34);
            btnMaintenance.Text = "Under maintenance";
            btnMaintenance.Click += btnMaintenance_Click;
            btnAvailable.Name = "btnAvailable";
            btnAvailable.Size = new System.Drawing.Size(120, 34);
            btnAvailable.Text = "Mark available";
            btnAvailable.Click += btnAvailable_Click;
            //
            // gridPcs
            //
            gridPcs.AllowUserToAddRows = false;
            gridPcs.AllowUserToDeleteRows = false;
            gridPcs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPcs.Columns.AddRange(new DataGridViewColumn[] { colPcLabel, colMaint, colNotes });
            gridPcs.Dock = DockStyle.Fill;
            gridPcs.Name = "gridPcs";
            gridPcs.ReadOnly = true;
            gridPcs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridPcs.CellFormatting += gridPcs_CellFormatting;
            colPcLabel.DataPropertyName = "PcLabel";
            colPcLabel.FillWeight = 60F;
            colPcLabel.HeaderText = "PC";
            colPcLabel.Name = "colPcLabel";
            colMaint.DataPropertyName = "IsUnderMaintenance";
            colMaint.FillWeight = 70F;
            colMaint.HeaderText = "Under maintenance";
            colMaint.Name = "colMaint";
            colNotes.DataPropertyName = "Notes";
            colNotes.FillWeight = 150F;
            colNotes.HeaderText = "Notes";
            colNotes.Name = "colNotes";
            //
            // LabsView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(split);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "LabsView";
            Size = new System.Drawing.Size(1000, 630);
            split.Panel1.ResumeLayout(false);
            split.Panel1.PerformLayout();
            split.Panel2.ResumeLayout(false);
            split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridLabs).EndInit();
            flpLabButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridPcs).EndInit();
            flpPcButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private SplitContainer split;
        private DataGridView gridLabs;
        private DataGridViewTextBoxColumn colLabName;
        private DataGridViewTextBoxColumn colBuilding;
        private DataGridViewCheckBoxColumn colActive;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colAvailable;
        private Label lblLabSummary;
        private FlowLayoutPanel flpLabButtons;
        private Button btnAddLab;
        private Button btnEditLab;
        private Button btnDeleteLab;
        private DataGridView gridPcs;
        private DataGridViewTextBoxColumn colPcLabel;
        private DataGridViewCheckBoxColumn colMaint;
        private DataGridViewTextBoxColumn colNotes;
        private FlowLayoutPanel flpPcButtons;
        private Button btnAddPc;
        private Button btnDeletePc;
        private Button btnMaintenance;
        private Button btnAvailable;
        private Label lblPcsTitle;
    }
}
