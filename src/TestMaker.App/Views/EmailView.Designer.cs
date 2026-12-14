#nullable disable
namespace TestMaker.App.Views
{
    partial class EmailView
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
            flpDrive = new FlowLayoutPanel();
            lblDrive = new Label();
            cboDrive = new ComboBox();
            lblInfo = new Label();
            split = new SplitContainer();
            txtBody = new TextBox();
            lblBody = new Label();
            txtSubject = new TextBox();
            lblSubject = new Label();
            flpAi = new FlowLayoutPanel();
            lblTone = new Label();
            cboTone = new ComboBox();
            txtInstructions = new TextBox();
            btnAiDraft = new Button();
            btnDefault = new Button();
            lblPlaceholders = new Label();
            flpTemplateButtons = new FlowLayoutPanel();
            btnSaveTemplate = new Button();
            lblTemplateStatus = new Label();
            txtPreview = new TextBox();
            lblPreview = new Label();
            gridStudents = new DataGridView();
            colRoll = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colLab = new DataGridViewTextBoxColumn();
            colStart = new DataGridViewTextBoxColumn();
            flpSend = new FlowLayoutPanel();
            btnExport = new Button();
            btnCopy = new Button();
            btnOpenMail = new Button();
            flpDrive.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            flpAi.SuspendLayout();
            flpTemplateButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridStudents).BeginInit();
            flpSend.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1100, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Student Emails (AI)";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(1100, 26);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "The AI writes one template; each student's lab, PC and time are filled in on this PC. Export all emails for mail merge, or open one in your mail app.";
            //
            // flpDrive
            //
            flpDrive.AutoSize = true;
            flpDrive.Controls.Add(lblDrive);
            flpDrive.Controls.Add(cboDrive);
            flpDrive.Controls.Add(lblInfo);
            flpDrive.Dock = DockStyle.Top;
            flpDrive.Name = "flpDrive";
            flpDrive.Padding = new Padding(0, 4, 0, 8);
            lblDrive.AutoSize = true;
            lblDrive.Margin = new Padding(0, 8, 6, 0);
            lblDrive.Name = "lblDrive";
            lblDrive.Text = "Drive:";
            cboDrive.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDrive.Name = "cboDrive";
            cboDrive.Size = new System.Drawing.Size(360, 25);
            cboDrive.SelectedIndexChanged += cboDrive_SelectedIndexChanged;
            lblInfo.AutoSize = true;
            lblInfo.Margin = new Padding(16, 8, 0, 0);
            lblInfo.Name = "lblInfo";
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.Name = "split";
            split.Panel1.Controls.Add(txtBody);
            split.Panel1.Controls.Add(lblBody);
            split.Panel1.Controls.Add(txtSubject);
            split.Panel1.Controls.Add(lblSubject);
            split.Panel1.Controls.Add(flpAi);
            split.Panel1.Controls.Add(lblPlaceholders);
            split.Panel1.Controls.Add(flpTemplateButtons);
            split.Panel1.Padding = new Padding(0, 0, 10, 0);
            split.Panel2.Controls.Add(txtPreview);
            split.Panel2.Controls.Add(lblPreview);
            split.Panel2.Controls.Add(gridStudents);
            split.Panel2.Controls.Add(flpSend);
            split.Panel2.Padding = new Padding(10, 0, 0, 0);
            split.Size = new System.Drawing.Size(1100, 560);
            split.SplitterDistance = 560;
            //
            // flpAi
            //
            flpAi.AutoSize = true;
            flpAi.Controls.Add(lblTone);
            flpAi.Controls.Add(cboTone);
            flpAi.Controls.Add(txtInstructions);
            flpAi.Controls.Add(btnAiDraft);
            flpAi.Controls.Add(btnDefault);
            flpAi.Dock = DockStyle.Top;
            flpAi.Name = "flpAi";
            flpAi.Padding = new Padding(0, 0, 0, 6);
            lblTone.AutoSize = true;
            lblTone.Margin = new Padding(0, 8, 4, 0);
            lblTone.Name = "lblTone";
            lblTone.Text = "Tone:";
            cboTone.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTone.Name = "cboTone";
            cboTone.Size = new System.Drawing.Size(100, 25);
            txtInstructions.Margin = new Padding(6, 5, 6, 3);
            txtInstructions.Name = "txtInstructions";
            txtInstructions.PlaceholderText = "Extra notes, e.g. 'bring a resume copy'";
            txtInstructions.Size = new System.Drawing.Size(240, 25);
            btnAiDraft.Name = "btnAiDraft";
            btnAiDraft.Size = new System.Drawing.Size(130, 34);
            btnAiDraft.Tag = "primary";
            btnAiDraft.Text = "Draft with AI";
            btnAiDraft.Click += btnAiDraft_Click;
            btnDefault.Name = "btnDefault";
            btnDefault.Size = new System.Drawing.Size(150, 34);
            btnDefault.Text = "Standard template";
            btnDefault.Click += btnDefault_Click;
            //
            // lblSubject / txtSubject
            //
            lblSubject.Dock = DockStyle.Top;
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new System.Drawing.Size(550, 22);
            lblSubject.Text = "Subject";
            txtSubject.Dock = DockStyle.Top;
            txtSubject.Name = "txtSubject";
            txtSubject.TextChanged += Template_TextChanged;
            //
            // lblBody / txtBody
            //
            lblBody.Dock = DockStyle.Top;
            lblBody.Name = "lblBody";
            lblBody.Padding = new Padding(0, 6, 0, 0);
            lblBody.Size = new System.Drawing.Size(550, 28);
            lblBody.Text = "Body";
            txtBody.AcceptsReturn = true;
            txtBody.Dock = DockStyle.Fill;
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.TextChanged += Template_TextChanged;
            //
            // lblPlaceholders
            //
            lblPlaceholders.Dock = DockStyle.Bottom;
            lblPlaceholders.Name = "lblPlaceholders";
            lblPlaceholders.Size = new System.Drawing.Size(550, 40);
            lblPlaceholders.Tag = "muted";
            //
            // flpTemplateButtons
            //
            flpTemplateButtons.AutoSize = true;
            flpTemplateButtons.Controls.Add(btnSaveTemplate);
            flpTemplateButtons.Controls.Add(lblTemplateStatus);
            flpTemplateButtons.Dock = DockStyle.Bottom;
            flpTemplateButtons.Name = "flpTemplateButtons";
            btnSaveTemplate.Name = "btnSaveTemplate";
            btnSaveTemplate.Size = new System.Drawing.Size(130, 34);
            btnSaveTemplate.Text = "Save template";
            btnSaveTemplate.Click += btnSaveTemplate_Click;
            lblTemplateStatus.AutoSize = true;
            lblTemplateStatus.Margin = new Padding(10, 10, 0, 0);
            lblTemplateStatus.Name = "lblTemplateStatus";
            //
            // gridStudents
            //
            gridStudents.AllowUserToAddRows = false;
            gridStudents.AllowUserToDeleteRows = false;
            gridStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridStudents.Columns.AddRange(new DataGridViewColumn[] { colRoll, colName, colEmail, colLab, colStart });
            gridStudents.Dock = DockStyle.Top;
            gridStudents.MultiSelect = false;
            gridStudents.Name = "gridStudents";
            gridStudents.ReadOnly = true;
            gridStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridStudents.Size = new System.Drawing.Size(520, 230);
            gridStudents.SelectionChanged += gridStudents_SelectionChanged;
            colRoll.DataPropertyName = "RollNo";
            colRoll.HeaderText = "Roll No";
            colRoll.Name = "colRoll";
            colName.DataPropertyName = "StudentName";
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 140F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colLab.DataPropertyName = "LabName";
            colLab.FillWeight = 70F;
            colLab.HeaderText = "Lab";
            colLab.Name = "colLab";
            colStart.DataPropertyName = "StartText";
            colStart.FillWeight = 60F;
            colStart.HeaderText = "Time";
            colStart.Name = "colStart";
            //
            // lblPreview
            //
            lblPreview.Dock = DockStyle.Top;
            lblPreview.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new System.Drawing.Size(520, 30);
            lblPreview.Text = "Preview for the selected student";
            lblPreview.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // txtPreview
            //
            txtPreview.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            txtPreview.Dock = DockStyle.Fill;
            txtPreview.Multiline = true;
            txtPreview.Name = "txtPreview";
            txtPreview.ReadOnly = true;
            txtPreview.ScrollBars = ScrollBars.Vertical;
            //
            // flpSend
            //
            flpSend.AutoSize = true;
            flpSend.Controls.Add(btnExport);
            flpSend.Controls.Add(btnCopy);
            flpSend.Controls.Add(btnOpenMail);
            flpSend.Dock = DockStyle.Bottom;
            flpSend.Name = "flpSend";
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(170, 34);
            btnExport.Tag = "primary";
            btnExport.Text = "Export all (Excel/CSV)";
            btnExport.Click += btnExport_Click;
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new System.Drawing.Size(80, 34);
            btnCopy.Text = "Copy";
            btnCopy.Click += btnCopy_Click;
            btnOpenMail.Name = "btnOpenMail";
            btnOpenMail.Size = new System.Drawing.Size(140, 34);
            btnOpenMail.Text = "Open in mail app";
            btnOpenMail.Click += btnOpenMail_Click;
            //
            // EmailView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(split);
            Controls.Add(flpDrive);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "EmailView";
            Size = new System.Drawing.Size(1100, 660);
            flpDrive.ResumeLayout(false);
            flpDrive.PerformLayout();
            split.Panel1.ResumeLayout(false);
            split.Panel1.PerformLayout();
            split.Panel2.ResumeLayout(false);
            split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            flpAi.ResumeLayout(false);
            flpAi.PerformLayout();
            flpTemplateButtons.ResumeLayout(false);
            flpTemplateButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridStudents).EndInit();
            flpSend.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel flpDrive;
        private Label lblDrive;
        private ComboBox cboDrive;
        private Label lblInfo;
        private SplitContainer split;
        private TextBox txtBody;
        private Label lblBody;
        private TextBox txtSubject;
        private Label lblSubject;
        private FlowLayoutPanel flpAi;
        private Label lblTone;
        private ComboBox cboTone;
        private TextBox txtInstructions;
        private Button btnAiDraft;
        private Button btnDefault;
        private Label lblPlaceholders;
        private FlowLayoutPanel flpTemplateButtons;
        private Button btnSaveTemplate;
        private Label lblTemplateStatus;
        private TextBox txtPreview;
        private Label lblPreview;
        private DataGridView gridStudents;
        private DataGridViewTextBoxColumn colRoll;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colLab;
        private DataGridViewTextBoxColumn colStart;
        private FlowLayoutPanel flpSend;
        private Button btnExport;
        private Button btnCopy;
        private Button btnOpenMail;
    }
}
