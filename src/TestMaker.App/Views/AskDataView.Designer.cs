#nullable disable
namespace TestMaker.App.Views
{
    partial class AskDataView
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
            tblAsk = new TableLayoutPanel();
            txtQuestion = new TextBox();
            btnAsk = new Button();
            cboExamples = new ComboBox();
            lblProvider = new Label();
            lblSqlCaption = new Label();
            txtSql = new TextBox();
            flpSqlButtons = new FlowLayoutPanel();
            btnRun = new Button();
            btnCopySql = new Button();
            btnExport = new Button();
            lblStatus = new Label();
            grid = new DataGridView();
            tblAsk.SuspendLayout();
            flpSqlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1000, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Ask the Database (AI)";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(1000, 26);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Ask in plain English. The AI sees only table and column names, and its query can read but never change data.";
            //
            // tblAsk
            //
            tblAsk.ColumnCount = 2;
            tblAsk.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblAsk.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblAsk.Controls.Add(txtQuestion, 0, 0);
            tblAsk.Controls.Add(btnAsk, 1, 0);
            tblAsk.Controls.Add(cboExamples, 0, 1);
            tblAsk.Controls.Add(lblProvider, 0, 2);
            tblAsk.Controls.Add(lblSqlCaption, 0, 3);
            tblAsk.Controls.Add(txtSql, 0, 4);
            tblAsk.Controls.Add(flpSqlButtons, 1, 4);
            tblAsk.Dock = DockStyle.Top;
            tblAsk.Name = "tblAsk";
            tblAsk.RowCount = 5;
            tblAsk.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblAsk.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblAsk.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblAsk.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tblAsk.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tblAsk.Size = new System.Drawing.Size(1000, 256);
            //
            // txtQuestion
            //
            txtQuestion.Dock = DockStyle.Fill;
            txtQuestion.Font = new System.Drawing.Font("Segoe UI", 11F);
            txtQuestion.Multiline = true;
            txtQuestion.Name = "txtQuestion";
            txtQuestion.PlaceholderText = "e.g. Which CSE students with CGPA above 8 are not shortlisted for any drive?";
            txtQuestion.KeyDown += txtQuestion_KeyDown;
            //
            // btnAsk
            //
            btnAsk.Dock = DockStyle.Fill;
            btnAsk.Name = "btnAsk";
            btnAsk.Tag = "primary";
            btnAsk.Text = "Ask";
            btnAsk.Click += btnAsk_Click;
            //
            // cboExamples
            //
            cboExamples.Dock = DockStyle.Fill;
            cboExamples.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExamples.Name = "cboExamples";
            cboExamples.SelectedIndexChanged += cboExamples_SelectedIndexChanged;
            //
            // lblProvider
            //
            lblProvider.Dock = DockStyle.Fill;
            tblAsk.SetColumnSpan(lblProvider, 2);
            lblProvider.Name = "lblProvider";
            lblProvider.Tag = "muted";
            lblProvider.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSqlCaption
            //
            lblSqlCaption.Dock = DockStyle.Fill;
            lblSqlCaption.Name = "lblSqlCaption";
            lblSqlCaption.Text = "Generated SQL (you can edit it and click Run again):";
            lblSqlCaption.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // txtSql
            //
            txtSql.Dock = DockStyle.Fill;
            txtSql.Font = new System.Drawing.Font("Consolas", 10F);
            txtSql.Multiline = true;
            txtSql.Name = "txtSql";
            txtSql.ScrollBars = ScrollBars.Vertical;
            //
            // flpSqlButtons
            //
            flpSqlButtons.Controls.Add(btnRun);
            flpSqlButtons.Controls.Add(btnCopySql);
            flpSqlButtons.Controls.Add(btnExport);
            flpSqlButtons.Dock = DockStyle.Fill;
            flpSqlButtons.FlowDirection = FlowDirection.TopDown;
            flpSqlButtons.Name = "flpSqlButtons";
            btnRun.Name = "btnRun";
            btnRun.Size = new System.Drawing.Size(140, 32);
            btnRun.Text = "Run SQL";
            btnRun.Click += btnRun_Click;
            btnCopySql.Name = "btnCopySql";
            btnCopySql.Size = new System.Drawing.Size(140, 32);
            btnCopySql.Text = "Copy SQL";
            btnCopySql.Click += btnCopySql_Click;
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(140, 32);
            btnExport.Text = "Export result";
            btnExport.Click += btnExport_Click;
            //
            // lblStatus
            //
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(1000, 30);
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            grid.Dock = DockStyle.Fill;
            grid.Name = "grid";
            grid.ReadOnly = true;
            //
            // AskDataView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(grid);
            Controls.Add(lblStatus);
            Controls.Add(tblAsk);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "AskDataView";
            Size = new System.Drawing.Size(1000, 640);
            tblAsk.ResumeLayout(false);
            tblAsk.PerformLayout();
            flpSqlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private TableLayoutPanel tblAsk;
        private TextBox txtQuestion;
        private Button btnAsk;
        private ComboBox cboExamples;
        private Label lblProvider;
        private Label lblSqlCaption;
        private TextBox txtSql;
        private FlowLayoutPanel flpSqlButtons;
        private Button btnRun;
        private Button btnCopySql;
        private Button btnExport;
        private Label lblStatus;
        private DataGridView grid;
    }
}
