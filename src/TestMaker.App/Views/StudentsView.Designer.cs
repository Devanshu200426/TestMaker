#nullable disable
namespace TestMaker.App.Views
{
    partial class StudentsView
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
            components = new System.ComponentModel.Container();
            lblTitle = new Label();
            lblSubtitle = new Label();
            flpToolbar = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnImport = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnExport = new Button();
            lblCount = new Label();
            grid = new DataGridView();
            colRoll = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colBranch = new DataGridViewTextBoxColumn();
            colCgpa = new DataGridViewTextBoxColumn();
            colBacklogs = new DataGridViewTextBoxColumn();
            colTenth = new DataGridViewTextBoxColumn();
            colTwelfth = new DataGridViewTextBoxColumn();
            colYear = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            searchTimer = new System.Windows.Forms.Timer(components);
            flpToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(900, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Students";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(900, 26);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Import the placement form responses (CSV or Excel). Re-importing updates students by roll number.";
            //
            // flpToolbar
            //
            flpToolbar.AutoSize = true;
            flpToolbar.Controls.Add(txtSearch);
            flpToolbar.Controls.Add(btnImport);
            flpToolbar.Controls.Add(btnAdd);
            flpToolbar.Controls.Add(btnEdit);
            flpToolbar.Controls.Add(btnDelete);
            flpToolbar.Controls.Add(btnExport);
            flpToolbar.Controls.Add(lblCount);
            flpToolbar.Dock = DockStyle.Top;
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(0, 6, 0, 8);
            //
            // txtSearch
            //
            txtSearch.Margin = new Padding(0, 6, 12, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search roll no, name, email or branch";
            txtSearch.Size = new System.Drawing.Size(280, 25);
            txtSearch.TextChanged += txtSearch_TextChanged;
            //
            // buttons
            //
            btnImport.Name = "btnImport";
            btnImport.Size = new System.Drawing.Size(150, 34);
            btnImport.Tag = "primary";
            btnImport.Text = "Import CSV / Excel";
            btnImport.Click += btnImport_Click;
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(80, 34);
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(80, 34);
            btnEdit.Text = "Edit";
            btnEdit.Click += btnEdit_Click;
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(80, 34);
            btnDelete.Tag = "danger";
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(90, 34);
            btnExport.Text = "Export";
            btnExport.Click += btnExport_Click;
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Margin = new Padding(12, 10, 3, 0);
            lblCount.Name = "lblCount";
            lblCount.Tag = "muted";
            lblCount.Text = "0 student(s)";
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Columns.AddRange(new DataGridViewColumn[] { colRoll, colName, colBranch, colCgpa, colBacklogs, colTenth, colTwelfth, colYear, colEmail, colPhone });
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.CellDoubleClick += grid_CellDoubleClick;
            //
            // columns
            //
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
            colBacklogs.FillWeight = 65F;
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
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 160F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colPhone.DataPropertyName = "Phone";
            colPhone.FillWeight = 90F;
            colPhone.HeaderText = "Phone";
            colPhone.Name = "colPhone";
            //
            // searchTimer
            //
            searchTimer.Interval = 350;
            searchTimer.Tick += searchTimer_Tick;
            //
            // StudentsView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(grid);
            Controls.Add(flpToolbar);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "StudentsView";
            Size = new System.Drawing.Size(900, 620);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel flpToolbar;
        private TextBox txtSearch;
        private Button btnImport;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnExport;
        private Label lblCount;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colRoll;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBranch;
        private DataGridViewTextBoxColumn colCgpa;
        private DataGridViewTextBoxColumn colBacklogs;
        private DataGridViewTextBoxColumn colTenth;
        private DataGridViewTextBoxColumn colTwelfth;
        private DataGridViewTextBoxColumn colYear;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colPhone;
        private System.Windows.Forms.Timer searchTimer;
    }
}
