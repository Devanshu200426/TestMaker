#nullable disable
namespace TestMaker.App.Forms
{
    partial class DriveEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel();
            lblCompany = new Label();
            txtCompany = new TextBox();
            lblRole = new Label();
            txtRole = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblTech = new Label();
            txtTech = new TextBox();
            lblJd = new Label();
            txtJd = new TextBox();
            lblCriteriaHeading = new Label();
            lblMinCgpa = new Label();
            txtMinCgpa = new TextBox();
            lblBranches = new Label();
            clbBranches = new CheckedListBox();
            lblMaxBacklogs = new Label();
            txtMaxBacklogs = new TextBox();
            lblMinTenth = new Label();
            txtMinTenth = new TextBox();
            lblMinTwelfth = new Label();
            txtMinTwelfth = new TextBox();
            lblYear = new Label();
            txtYear = new TextBox();
            lblPreview = new Label();
            flpButtons = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            layout.SuspendLayout();
            flpButtons.SuspendLayout();
            SuspendLayout();
            //
            // layout
            //
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(lblCompany, 0, 0);
            layout.Controls.Add(txtCompany, 1, 0);
            layout.Controls.Add(lblRole, 0, 1);
            layout.Controls.Add(txtRole, 1, 1);
            layout.Controls.Add(lblDate, 0, 2);
            layout.Controls.Add(dtpDate, 1, 2);
            layout.Controls.Add(lblTech, 0, 3);
            layout.Controls.Add(txtTech, 1, 3);
            layout.Controls.Add(lblJd, 0, 4);
            layout.Controls.Add(txtJd, 1, 4);
            layout.Controls.Add(lblCriteriaHeading, 0, 5);
            layout.Controls.Add(lblMinCgpa, 0, 6);
            layout.Controls.Add(txtMinCgpa, 1, 6);
            layout.Controls.Add(lblBranches, 0, 7);
            layout.Controls.Add(clbBranches, 1, 7);
            layout.Controls.Add(lblMaxBacklogs, 0, 8);
            layout.Controls.Add(txtMaxBacklogs, 1, 8);
            layout.Controls.Add(lblMinTenth, 0, 9);
            layout.Controls.Add(txtMinTenth, 1, 9);
            layout.Controls.Add(lblMinTwelfth, 0, 10);
            layout.Controls.Add(txtMinTwelfth, 1, 10);
            layout.Controls.Add(lblYear, 0, 11);
            layout.Controls.Add(txtYear, 1, 11);
            layout.Controls.Add(lblPreview, 0, 12);
            layout.Dock = DockStyle.Fill;
            layout.Name = "layout";
            layout.Padding = new Padding(16, 14, 16, 0);
            layout.RowCount = 13;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            //
            // drive details
            //
            lblCompany.Anchor = AnchorStyles.Left;
            lblCompany.AutoSize = true;
            lblCompany.Name = "lblCompany";
            lblCompany.Text = "Company *";
            txtCompany.Dock = DockStyle.Fill;
            txtCompany.Name = "txtCompany";
            lblRole.Anchor = AnchorStyles.Left;
            lblRole.AutoSize = true;
            lblRole.Name = "lblRole";
            lblRole.Text = "Job role";
            txtRole.Dock = DockStyle.Fill;
            txtRole.Name = "txtRole";
            txtRole.PlaceholderText = "e.g. Associate Software Engineer";
            lblDate.Anchor = AnchorStyles.Left;
            lblDate.AutoSize = true;
            lblDate.Name = "lblDate";
            lblDate.Text = "Drive date";
            dtpDate.CustomFormat = "dd MMM yyyy";
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Name = "dtpDate";
            dtpDate.ShowCheckBox = true;
            dtpDate.Size = new System.Drawing.Size(170, 25);
            lblTech.Anchor = AnchorStyles.Left;
            lblTech.AutoSize = true;
            lblTech.Name = "lblTech";
            lblTech.Text = "Tech stack";
            txtTech.Dock = DockStyle.Fill;
            txtTech.Name = "txtTech";
            txtTech.PlaceholderText = "e.g. Java, Spring Boot, SQL, DSA";
            lblJd.AutoSize = true;
            lblJd.Margin = new Padding(3, 6, 3, 0);
            lblJd.Name = "lblJd";
            lblJd.Text = "Job description\r\n(used for AI mock tests)";
            txtJd.Dock = DockStyle.Fill;
            txtJd.Multiline = true;
            txtJd.Name = "txtJd";
            txtJd.ScrollBars = ScrollBars.Vertical;
            //
            // lblCriteriaHeading
            //
            lblCriteriaHeading.AutoSize = true;
            lblCriteriaHeading.Anchor = AnchorStyles.Left;
            layout.SetColumnSpan(lblCriteriaHeading, 2);
            lblCriteriaHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            lblCriteriaHeading.Name = "lblCriteriaHeading";
            lblCriteriaHeading.Text = "Eligibility criteria  (leave a box blank to skip that rule)";
            //
            // criteria
            //
            lblMinCgpa.Anchor = AnchorStyles.Left;
            lblMinCgpa.AutoSize = true;
            lblMinCgpa.Name = "lblMinCgpa";
            lblMinCgpa.Text = "Minimum CGPA";
            txtMinCgpa.Name = "txtMinCgpa";
            txtMinCgpa.Size = new System.Drawing.Size(90, 25);
            txtMinCgpa.TextChanged += Criteria_Changed;
            lblBranches.AutoSize = true;
            lblBranches.Margin = new Padding(3, 6, 3, 0);
            lblBranches.Name = "lblBranches";
            lblBranches.Text = "Allowed branches\r\n(none ticked = all)";
            clbBranches.CheckOnClick = true;
            clbBranches.Dock = DockStyle.Fill;
            clbBranches.MultiColumn = true;
            clbBranches.ColumnWidth = 110;
            clbBranches.Name = "clbBranches";
            clbBranches.ItemCheck += clbBranches_ItemCheck;
            lblMaxBacklogs.Anchor = AnchorStyles.Left;
            lblMaxBacklogs.AutoSize = true;
            lblMaxBacklogs.Name = "lblMaxBacklogs";
            lblMaxBacklogs.Text = "Max active backlogs";
            txtMaxBacklogs.Name = "txtMaxBacklogs";
            txtMaxBacklogs.Size = new System.Drawing.Size(90, 25);
            txtMaxBacklogs.TextChanged += Criteria_Changed;
            lblMinTenth.Anchor = AnchorStyles.Left;
            lblMinTenth.AutoSize = true;
            lblMinTenth.Name = "lblMinTenth";
            lblMinTenth.Text = "Minimum 10th %";
            txtMinTenth.Name = "txtMinTenth";
            txtMinTenth.Size = new System.Drawing.Size(90, 25);
            txtMinTenth.TextChanged += Criteria_Changed;
            lblMinTwelfth.Anchor = AnchorStyles.Left;
            lblMinTwelfth.AutoSize = true;
            lblMinTwelfth.Name = "lblMinTwelfth";
            lblMinTwelfth.Text = "Minimum 12th %";
            txtMinTwelfth.Name = "txtMinTwelfth";
            txtMinTwelfth.Size = new System.Drawing.Size(90, 25);
            txtMinTwelfth.TextChanged += Criteria_Changed;
            lblYear.Anchor = AnchorStyles.Left;
            lblYear.AutoSize = true;
            lblYear.Name = "lblYear";
            lblYear.Text = "Passing year (batch)";
            txtYear.Name = "txtYear";
            txtYear.Size = new System.Drawing.Size(90, 25);
            txtYear.TextChanged += Criteria_Changed;
            //
            // lblPreview
            //
            lblPreview.Anchor = AnchorStyles.Left;
            lblPreview.AutoSize = true;
            layout.SetColumnSpan(lblPreview, 2);
            lblPreview.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            lblPreview.Name = "lblPreview";
            lblPreview.Text = "";
            //
            // flpButtons
            //
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Controls.Add(btnSave);
            flpButtons.Dock = DockStyle.Bottom;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(12, 8, 12, 8);
            flpButtons.Size = new System.Drawing.Size(620, 56);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(90, 34);
            btnCancel.Text = "Cancel";
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(110, 34);
            btnSave.Tag = "primary";
            btnSave.Text = "Save drive";
            btnSave.Click += btnSave_Click;
            //
            // DriveEditForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(620, 680);
            Controls.Add(layout);
            Controls.Add(flpButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DriveEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Placement drive";
            Load += DriveEditForm_Load;
            layout.ResumeLayout(false);
            layout.PerformLayout();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layout;
        private Label lblCompany;
        private TextBox txtCompany;
        private Label lblRole;
        private TextBox txtRole;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblTech;
        private TextBox txtTech;
        private Label lblJd;
        private TextBox txtJd;
        private Label lblCriteriaHeading;
        private Label lblMinCgpa;
        private TextBox txtMinCgpa;
        private Label lblBranches;
        private CheckedListBox clbBranches;
        private Label lblMaxBacklogs;
        private TextBox txtMaxBacklogs;
        private Label lblMinTenth;
        private TextBox txtMinTenth;
        private Label lblMinTwelfth;
        private TextBox txtMinTwelfth;
        private Label lblYear;
        private TextBox txtYear;
        private Label lblPreview;
        private FlowLayoutPanel flpButtons;
        private Button btnCancel;
        private Button btnSave;
    }
}
