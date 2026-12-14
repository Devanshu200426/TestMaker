#nullable disable
namespace TestMaker.App.Forms
{
    partial class ImportForm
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
            pnlTop = new Panel();
            lblFile = new Label();
            btnBrowse = new Button();
            split = new SplitContainer();
            lblMapHeading = new Label();
            tblMap = new TableLayoutPanel();
            tabs = new TabControl();
            tabPreview = new TabPage();
            gridPreview = new DataGridView();
            tabIssues = new TabPage();
            gridIssues = new DataGridView();
            pnlBottom = new Panel();
            lblSummary = new Label();
            btnImport = new Button();
            btnCancel = new Button();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            tabs.SuspendLayout();
            tabPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPreview).BeginInit();
            tabIssues.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridIssues).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.Controls.Add(lblFile);
            pnlTop.Controls.Add(btnBrowse);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(14, 12, 14, 8);
            pnlTop.Size = new System.Drawing.Size(1100, 58);
            //
            // btnBrowse
            //
            btnBrowse.Dock = DockStyle.Left;
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new System.Drawing.Size(150, 38);
            btnBrowse.Tag = "primary";
            btnBrowse.Text = "Choose file...";
            btnBrowse.Click += btnBrowse_Click;
            //
            // lblFile
            //
            lblFile.Dock = DockStyle.Fill;
            lblFile.Name = "lblFile";
            lblFile.Padding = new Padding(12, 0, 0, 0);
            lblFile.Tag = "muted";
            lblFile.Text = "No file chosen. Google Forms: Responses > Download (.csv). Excel: save as .xlsx or .csv.";
            lblFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.FixedPanel = FixedPanel.Panel1;
            split.Name = "split";
            split.Panel1.Controls.Add(tblMap);
            split.Panel1.Controls.Add(lblMapHeading);
            split.Panel1.Padding = new Padding(14, 0, 8, 0);
            split.Panel2.Controls.Add(tabs);
            split.Panel2.Padding = new Padding(0, 0, 14, 0);
            split.Size = new System.Drawing.Size(1100, 520);
            split.SplitterDistance = 330;
            //
            // lblMapHeading
            //
            lblMapHeading.Dock = DockStyle.Top;
            lblMapHeading.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            lblMapHeading.Name = "lblMapHeading";
            lblMapHeading.Size = new System.Drawing.Size(308, 30);
            lblMapHeading.Text = "Which column holds...";
            //
            // tblMap
            //
            tblMap.ColumnCount = 2;
            tblMap.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tblMap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMap.Dock = DockStyle.Fill;
            tblMap.Name = "tblMap";
            //
            // tabs
            //
            tabs.Controls.Add(tabPreview);
            tabs.Controls.Add(tabIssues);
            tabs.Dock = DockStyle.Fill;
            tabs.Name = "tabs";
            //
            // tabPreview
            //
            tabPreview.Controls.Add(gridPreview);
            tabPreview.Name = "tabPreview";
            tabPreview.Text = "Cleaned students";
            //
            // gridPreview
            //
            gridPreview.AllowUserToAddRows = false;
            gridPreview.AllowUserToDeleteRows = false;
            gridPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridPreview.Dock = DockStyle.Fill;
            gridPreview.Name = "gridPreview";
            gridPreview.ReadOnly = true;
            //
            // tabIssues
            //
            tabIssues.Controls.Add(gridIssues);
            tabIssues.Name = "tabIssues";
            tabIssues.Text = "Issues";
            //
            // gridIssues
            //
            gridIssues.AllowUserToAddRows = false;
            gridIssues.AllowUserToDeleteRows = false;
            gridIssues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridIssues.Dock = DockStyle.Fill;
            gridIssues.Name = "gridIssues";
            gridIssues.ReadOnly = true;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(lblSummary);
            pnlBottom.Controls.Add(btnImport);
            pnlBottom.Controls.Add(btnCancel);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(14, 10, 14, 10);
            pnlBottom.Size = new System.Drawing.Size(1100, 58);
            //
            // lblSummary
            //
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Name = "lblSummary";
            lblSummary.Text = "";
            lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnImport
            //
            btnImport.Dock = DockStyle.Right;
            btnImport.Name = "btnImport";
            btnImport.Size = new System.Drawing.Size(150, 38);
            btnImport.Tag = "primary";
            btnImport.Text = "Import students";
            btnImport.Click += btnImport_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Dock = DockStyle.Right;
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(100, 38);
            btnCancel.Text = "Cancel";
            //
            // ImportForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(1100, 640);
            Controls.Add(split);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            MinimizeBox = false;
            MinimumSize = new System.Drawing.Size(900, 520);
            Name = "ImportForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Import students";
            pnlTop.ResumeLayout(false);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            tabs.ResumeLayout(false);
            tabPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridPreview).EndInit();
            tabIssues.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridIssues).EndInit();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblFile;
        private Button btnBrowse;
        private SplitContainer split;
        private Label lblMapHeading;
        private TableLayoutPanel tblMap;
        private TabControl tabs;
        private TabPage tabPreview;
        private DataGridView gridPreview;
        private TabPage tabIssues;
        private DataGridView gridIssues;
        private Panel pnlBottom;
        private Label lblSummary;
        private Button btnImport;
        private Button btnCancel;
    }
}
