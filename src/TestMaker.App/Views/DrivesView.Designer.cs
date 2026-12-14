#nullable disable
namespace TestMaker.App.Views
{
    partial class DrivesView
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
            gridDrives = new DataGridView();
            colCompany = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colCriteria = new DataGridViewTextBoxColumn();
            flpDriveButtons = new FlowLayoutPanel();
            btnNew = new Button();
            btnEditDrive = new Button();
            btnDeleteDrive = new Button();
            gridShortlist = new DataGridView();
            colRoll = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colBranch = new DataGridViewTextBoxColumn();
            colCgpa = new DataGridViewTextBoxColumn();
            colBacklogs = new DataGridViewTextBoxColumn();
            colTenth = new DataGridViewTextBoxColumn();
            colTwelfth = new DataGridViewTextBoxColumn();
            colYear = new DataGridViewTextBoxColumn();
            lblShortlistInfo = new Label();
            flpShortlistButtons = new FlowLayoutPanel();
            btnShortlist = new Button();
            btnRemove = new Button();
            btnExportShortlist = new Button();
            lblCriteria = new Label();
            lblDriveName = new Label();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridDrives).BeginInit();
            flpDriveButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridShortlist).BeginInit();
            flpShortlistButtons.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1000, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Drives & Shortlist";
            lblTitle.UseMnemonic = false;
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(1000, 30);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Create a drive with the company's criteria, then generate the shortlist of eligible students.";
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.Name = "split";
            split.Panel1.Controls.Add(gridDrives);
            split.Panel1.Controls.Add(flpDriveButtons);
            split.Panel1.Padding = new Padding(0, 0, 10, 0);
            split.Panel2.Controls.Add(gridShortlist);
            split.Panel2.Controls.Add(lblShortlistInfo);
            split.Panel2.Controls.Add(flpShortlistButtons);
            split.Panel2.Controls.Add(lblCriteria);
            split.Panel2.Controls.Add(lblDriveName);
            split.Panel2.Padding = new Padding(10, 0, 0, 0);
            split.Size = new System.Drawing.Size(1000, 560);
            split.SplitterDistance = 420;
            //
            // flpDriveButtons
            //
            flpDriveButtons.AutoSize = true;
            flpDriveButtons.Controls.Add(btnNew);
            flpDriveButtons.Controls.Add(btnEditDrive);
            flpDriveButtons.Controls.Add(btnDeleteDrive);
            flpDriveButtons.Dock = DockStyle.Top;
            flpDriveButtons.Name = "flpDriveButtons";
            flpDriveButtons.Padding = new Padding(0, 4, 0, 6);
            btnNew.Name = "btnNew";
            btnNew.Size = new System.Drawing.Size(110, 34);
            btnNew.Tag = "primary";
            btnNew.Text = "New drive";
            btnNew.Click += btnNew_Click;
            btnEditDrive.Name = "btnEditDrive";
            btnEditDrive.Size = new System.Drawing.Size(80, 34);
            btnEditDrive.Text = "Edit";
            btnEditDrive.Click += btnEditDrive_Click;
            btnDeleteDrive.Name = "btnDeleteDrive";
            btnDeleteDrive.Size = new System.Drawing.Size(80, 34);
            btnDeleteDrive.Tag = "danger";
            btnDeleteDrive.Text = "Delete";
            btnDeleteDrive.Click += btnDeleteDrive_Click;
            //
            // gridDrives
            //
            gridDrives.AllowUserToAddRows = false;
            gridDrives.AllowUserToDeleteRows = false;
            gridDrives.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridDrives.Columns.AddRange(new DataGridViewColumn[] { colCompany, colRole, colDate, colCriteria });
            gridDrives.Dock = DockStyle.Fill;
            gridDrives.MultiSelect = false;
            gridDrives.Name = "gridDrives";
            gridDrives.ReadOnly = true;
            gridDrives.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridDrives.CellDoubleClick += gridDrives_CellDoubleClick;
            gridDrives.SelectionChanged += gridDrives_SelectionChanged;
            colCompany.DataPropertyName = "CompanyName";
            colCompany.HeaderText = "Company";
            colCompany.Name = "colCompany";
            colRole.DataPropertyName = "JobRole";
            colRole.HeaderText = "Role";
            colRole.Name = "colRole";
            colDate.DataPropertyName = "DriveDate";
            colDate.DefaultCellStyle.Format = "dd MMM yyyy";
            colDate.FillWeight = 70F;
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colCriteria.DataPropertyName = "CriteriaSummary";
            colCriteria.FillWeight = 150F;
            colCriteria.HeaderText = "Criteria";
            colCriteria.Name = "colCriteria";
            //
            // lblDriveName
            //
            lblDriveName.Dock = DockStyle.Top;
            lblDriveName.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            lblDriveName.Name = "lblDriveName";
            lblDriveName.Size = new System.Drawing.Size(560, 32);
            lblDriveName.Text = "Select a drive";
            lblDriveName.UseMnemonic = false;
            //
            // lblCriteria
            //
            lblCriteria.Dock = DockStyle.Top;
            lblCriteria.Name = "lblCriteria";
            lblCriteria.Size = new System.Drawing.Size(560, 24);
            lblCriteria.Tag = "muted";
            lblCriteria.UseMnemonic = false;
            //
            // flpShortlistButtons
            //
            flpShortlistButtons.AutoSize = true;
            flpShortlistButtons.Controls.Add(btnShortlist);
            flpShortlistButtons.Controls.Add(btnRemove);
            flpShortlistButtons.Controls.Add(btnExportShortlist);
            flpShortlistButtons.Dock = DockStyle.Top;
            flpShortlistButtons.Name = "flpShortlistButtons";
            flpShortlistButtons.Padding = new Padding(0, 4, 0, 4);
            btnShortlist.Name = "btnShortlist";
            btnShortlist.Size = new System.Drawing.Size(150, 34);
            btnShortlist.Tag = "primary";
            btnShortlist.Text = "Generate shortlist";
            btnShortlist.Click += btnShortlist_Click;
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new System.Drawing.Size(140, 34);
            btnRemove.Text = "Remove selected";
            btnRemove.Click += btnRemove_Click;
            btnExportShortlist.Name = "btnExportShortlist";
            btnExportShortlist.Size = new System.Drawing.Size(90, 34);
            btnExportShortlist.Text = "Export";
            btnExportShortlist.Click += btnExportShortlist_Click;
            //
            // lblShortlistInfo
            //
            lblShortlistInfo.Dock = DockStyle.Top;
            lblShortlistInfo.Name = "lblShortlistInfo";
            lblShortlistInfo.Size = new System.Drawing.Size(560, 28);
            lblShortlistInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // gridShortlist
            //
            gridShortlist.AllowUserToAddRows = false;
            gridShortlist.AllowUserToDeleteRows = false;
            gridShortlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridShortlist.Columns.AddRange(new DataGridViewColumn[] { colRoll, colName, colBranch, colCgpa, colBacklogs, colTenth, colTwelfth, colYear });
            gridShortlist.Dock = DockStyle.Fill;
            gridShortlist.Name = "gridShortlist";
            gridShortlist.ReadOnly = true;
            gridShortlist.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            colRoll.DataPropertyName = "RollNo";
            colRoll.FillWeight = 110F;
            colRoll.HeaderText = "Roll No";
            colRoll.Name = "colRoll";
            colName.DataPropertyName = "FullName";
            colName.FillWeight = 150F;
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colBranch.DataPropertyName = "Branch";
            colBranch.FillWeight = 70F;
            colBranch.HeaderText = "Branch";
            colBranch.Name = "colBranch";
            colCgpa.DataPropertyName = "Cgpa";
            colCgpa.FillWeight = 55F;
            colCgpa.HeaderText = "CGPA";
            colCgpa.Name = "colCgpa";
            colBacklogs.DataPropertyName = "ActiveBacklogs";
            colBacklogs.FillWeight = 60F;
            colBacklogs.HeaderText = "Backlogs";
            colBacklogs.Name = "colBacklogs";
            colTenth.DataPropertyName = "TenthPercent";
            colTenth.FillWeight = 55F;
            colTenth.HeaderText = "10th %";
            colTenth.Name = "colTenth";
            colTwelfth.DataPropertyName = "TwelfthPercent";
            colTwelfth.FillWeight = 55F;
            colTwelfth.HeaderText = "12th %";
            colTwelfth.Name = "colTwelfth";
            colYear.DataPropertyName = "PassingYear";
            colYear.FillWeight = 55F;
            colYear.HeaderText = "Batch";
            colYear.Name = "colYear";
            //
            // DrivesView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(split);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "DrivesView";
            Size = new System.Drawing.Size(1000, 630);
            split.Panel1.ResumeLayout(false);
            split.Panel1.PerformLayout();
            split.Panel2.ResumeLayout(false);
            split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridDrives).EndInit();
            flpDriveButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridShortlist).EndInit();
            flpShortlistButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private SplitContainer split;
        private DataGridView gridDrives;
        private DataGridViewTextBoxColumn colCompany;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colCriteria;
        private FlowLayoutPanel flpDriveButtons;
        private Button btnNew;
        private Button btnEditDrive;
        private Button btnDeleteDrive;
        private DataGridView gridShortlist;
        private DataGridViewTextBoxColumn colRoll;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBranch;
        private DataGridViewTextBoxColumn colCgpa;
        private DataGridViewTextBoxColumn colBacklogs;
        private DataGridViewTextBoxColumn colTenth;
        private DataGridViewTextBoxColumn colTwelfth;
        private DataGridViewTextBoxColumn colYear;
        private Label lblShortlistInfo;
        private FlowLayoutPanel flpShortlistButtons;
        private Button btnShortlist;
        private Button btnRemove;
        private Button btnExportShortlist;
        private Label lblCriteria;
        private Label lblDriveName;
    }
}
