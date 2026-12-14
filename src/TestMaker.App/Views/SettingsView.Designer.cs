#nullable disable
namespace TestMaker.App.Views
{
    partial class SettingsView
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
            pnlScroll = new Panel();
            grpAccount = new GroupBox();
            btnChangePassword = new Button();
            grpInstitute = new GroupBox();
            tblInstitute = new TableLayoutPanel();
            lblInstitute = new Label();
            txtInstitute = new TextBox();
            lblSignature = new Label();
            txtSignature = new TextBox();
            grpAi = new GroupBox();
            tblAi = new TableLayoutPanel();
            lblProvider = new Label();
            cboProvider = new ComboBox();
            lblGeminiKey = new Label();
            txtGeminiKey = new TextBox();
            lnkGeminiKey = new LinkLabel();
            lblGeminiModel = new Label();
            txtGeminiModel = new TextBox();
            lblOpenAiKey = new Label();
            txtOpenAiKey = new TextBox();
            lnkOpenAiKey = new LinkLabel();
            lblOpenAiModel = new Label();
            txtOpenAiModel = new TextBox();
            btnTestAi = new Button();
            lblAiStatus = new Label();
            grpDb = new GroupBox();
            tblDb = new TableLayoutPanel();
            lblServer = new Label();
            cboServer = new ComboBox();
            lblServerHint = new Label();
            lblDatabase = new Label();
            txtDatabase = new TextBox();
            lblAuth = new Label();
            flpAuth = new FlowLayoutPanel();
            rdoWindows = new RadioButton();
            rdoSql = new RadioButton();
            lblSqlUser = new Label();
            txtSqlUser = new TextBox();
            lblSqlPassword = new Label();
            txtSqlPassword = new TextBox();
            flpDbButtons = new FlowLayoutPanel();
            btnTestDb = new Button();
            btnCreateDb = new Button();
            lblDbStatus = new Label();
            pnlBottom = new Panel();
            lblPath = new Label();
            lblSaveStatus = new Label();
            btnSave = new Button();
            pnlScroll.SuspendLayout();
            grpAccount.SuspendLayout();
            grpInstitute.SuspendLayout();
            tblInstitute.SuspendLayout();
            grpAi.SuspendLayout();
            tblAi.SuspendLayout();
            grpDb.SuspendLayout();
            tblDb.SuspendLayout();
            flpAuth.SuspendLayout();
            flpDbButtons.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(860, 44);
            lblTitle.Tag = "title";
            lblTitle.Text = "Settings";
            //
            // pnlScroll
            //
            pnlScroll.AutoScroll = true;
            pnlScroll.Controls.Add(grpAccount);
            pnlScroll.Controls.Add(grpInstitute);
            pnlScroll.Controls.Add(grpAi);
            pnlScroll.Controls.Add(grpDb);
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Padding = new Padding(0, 0, 12, 0);
            //
            // grpDb
            //
            grpDb.Controls.Add(tblDb);
            grpDb.Dock = DockStyle.Top;
            grpDb.Name = "grpDb";
            grpDb.Padding = new Padding(12, 8, 12, 8);
            grpDb.Size = new System.Drawing.Size(848, 300);
            grpDb.Text = "Database (Microsoft SQL Server)";
            tblDb.ColumnCount = 3;
            tblDb.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblDb.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tblDb.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDb.Controls.Add(lblServer, 0, 0);
            tblDb.Controls.Add(cboServer, 1, 0);
            tblDb.Controls.Add(lblServerHint, 2, 0);
            tblDb.Controls.Add(lblDatabase, 0, 1);
            tblDb.Controls.Add(txtDatabase, 1, 1);
            tblDb.Controls.Add(lblAuth, 0, 2);
            tblDb.Controls.Add(flpAuth, 1, 2);
            tblDb.Controls.Add(lblSqlUser, 0, 3);
            tblDb.Controls.Add(txtSqlUser, 1, 3);
            tblDb.Controls.Add(lblSqlPassword, 0, 4);
            tblDb.Controls.Add(txtSqlPassword, 1, 4);
            tblDb.Controls.Add(flpDbButtons, 1, 5);
            tblDb.Controls.Add(lblDbStatus, 0, 6);
            tblDb.Dock = DockStyle.Fill;
            tblDb.Name = "tblDb";
            tblDb.RowCount = 7;
            tblDb.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblDb.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblDb.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblDb.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblDb.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblDb.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblDb.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblServer.Anchor = AnchorStyles.Left;
            lblServer.AutoSize = true;
            lblServer.Name = "lblServer";
            lblServer.Text = "Server name";
            cboServer.Dock = DockStyle.Fill;
            cboServer.Name = "cboServer";
            lblServerHint.Anchor = AnchorStyles.Left;
            lblServerHint.AutoSize = true;
            lblServerHint.Name = "lblServerHint";
            lblServerHint.Tag = "muted";
            lblServerHint.Text = "Use the same name you type in SSMS's Connect dialog.";
            lblDatabase.Anchor = AnchorStyles.Left;
            lblDatabase.AutoSize = true;
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Text = "Database name";
            txtDatabase.Dock = DockStyle.Fill;
            txtDatabase.Name = "txtDatabase";
            lblAuth.Anchor = AnchorStyles.Left;
            lblAuth.AutoSize = true;
            lblAuth.Name = "lblAuth";
            lblAuth.Text = "Authentication";
            flpAuth.Controls.Add(rdoWindows);
            flpAuth.Controls.Add(rdoSql);
            flpAuth.Dock = DockStyle.Fill;
            flpAuth.Margin = new Padding(0);
            flpAuth.Name = "flpAuth";
            rdoWindows.AutoSize = true;
            rdoWindows.Checked = true;
            rdoWindows.Name = "rdoWindows";
            rdoWindows.TabStop = true;
            rdoWindows.Text = "Windows";
            rdoWindows.CheckedChanged += Auth_CheckedChanged;
            rdoSql.AutoSize = true;
            rdoSql.Name = "rdoSql";
            rdoSql.Text = "SQL Server login";
            rdoSql.CheckedChanged += Auth_CheckedChanged;
            lblSqlUser.Anchor = AnchorStyles.Left;
            lblSqlUser.AutoSize = true;
            lblSqlUser.Name = "lblSqlUser";
            lblSqlUser.Text = "SQL user";
            txtSqlUser.Dock = DockStyle.Fill;
            txtSqlUser.Name = "txtSqlUser";
            lblSqlPassword.Anchor = AnchorStyles.Left;
            lblSqlPassword.AutoSize = true;
            lblSqlPassword.Name = "lblSqlPassword";
            lblSqlPassword.Text = "SQL password";
            txtSqlPassword.Dock = DockStyle.Fill;
            txtSqlPassword.Name = "txtSqlPassword";
            txtSqlPassword.UseSystemPasswordChar = true;
            flpDbButtons.Controls.Add(btnTestDb);
            flpDbButtons.Controls.Add(btnCreateDb);
            tblDb.SetColumnSpan(flpDbButtons, 2);
            flpDbButtons.Dock = DockStyle.Fill;
            flpDbButtons.Margin = new Padding(0);
            flpDbButtons.Name = "flpDbButtons";
            btnTestDb.Name = "btnTestDb";
            btnTestDb.Size = new System.Drawing.Size(130, 34);
            btnTestDb.Text = "Test connection";
            btnTestDb.Click += btnTestDb_Click;
            btnCreateDb.Name = "btnCreateDb";
            btnCreateDb.Size = new System.Drawing.Size(190, 34);
            btnCreateDb.Tag = "primary";
            btnCreateDb.Text = "Create / update database";
            btnCreateDb.Click += btnCreateDb_Click;
            tblDb.SetColumnSpan(lblDbStatus, 3);
            lblDbStatus.Dock = DockStyle.Fill;
            lblDbStatus.Name = "lblDbStatus";
            //
            // grpAi
            //
            grpAi.Controls.Add(tblAi);
            grpAi.Dock = DockStyle.Top;
            grpAi.Name = "grpAi";
            grpAi.Padding = new Padding(12, 8, 12, 8);
            grpAi.Size = new System.Drawing.Size(848, 290);
            grpAi.Text = "AI provider (for mock tests, plain-English queries and emails)";
            tblAi.ColumnCount = 3;
            tblAi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblAi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tblAi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblAi.Controls.Add(lblProvider, 0, 0);
            tblAi.Controls.Add(cboProvider, 1, 0);
            tblAi.Controls.Add(lblGeminiKey, 0, 1);
            tblAi.Controls.Add(txtGeminiKey, 1, 1);
            tblAi.Controls.Add(lnkGeminiKey, 2, 1);
            tblAi.Controls.Add(lblGeminiModel, 0, 2);
            tblAi.Controls.Add(txtGeminiModel, 1, 2);
            tblAi.Controls.Add(lblOpenAiKey, 0, 3);
            tblAi.Controls.Add(txtOpenAiKey, 1, 3);
            tblAi.Controls.Add(lnkOpenAiKey, 2, 3);
            tblAi.Controls.Add(lblOpenAiModel, 0, 4);
            tblAi.Controls.Add(txtOpenAiModel, 1, 4);
            tblAi.Controls.Add(btnTestAi, 1, 5);
            tblAi.Controls.Add(lblAiStatus, 0, 6);
            tblAi.Dock = DockStyle.Fill;
            tblAi.Name = "tblAi";
            tblAi.RowCount = 7;
            tblAi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblAi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblAi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblAi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblAi.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblAi.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblAi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblProvider.Anchor = AnchorStyles.Left;
            lblProvider.AutoSize = true;
            lblProvider.Name = "lblProvider";
            lblProvider.Text = "Use";
            cboProvider.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProvider.Dock = DockStyle.Fill;
            cboProvider.Name = "cboProvider";
            lblGeminiKey.Anchor = AnchorStyles.Left;
            lblGeminiKey.AutoSize = true;
            lblGeminiKey.Name = "lblGeminiKey";
            lblGeminiKey.Text = "Gemini API key";
            txtGeminiKey.Dock = DockStyle.Fill;
            txtGeminiKey.Name = "txtGeminiKey";
            txtGeminiKey.UseSystemPasswordChar = true;
            lnkGeminiKey.Anchor = AnchorStyles.Left;
            lnkGeminiKey.AutoSize = true;
            lnkGeminiKey.Name = "lnkGeminiKey";
            lnkGeminiKey.TabStop = true;
            lnkGeminiKey.Text = "Get a key (Google AI Studio)";
            lnkGeminiKey.LinkClicked += lnkGeminiKey_LinkClicked;
            lblGeminiModel.Anchor = AnchorStyles.Left;
            lblGeminiModel.AutoSize = true;
            lblGeminiModel.Name = "lblGeminiModel";
            lblGeminiModel.Text = "Gemini model";
            txtGeminiModel.Dock = DockStyle.Fill;
            txtGeminiModel.Name = "txtGeminiModel";
            lblOpenAiKey.Anchor = AnchorStyles.Left;
            lblOpenAiKey.AutoSize = true;
            lblOpenAiKey.Name = "lblOpenAiKey";
            lblOpenAiKey.Text = "OpenAI API key";
            txtOpenAiKey.Dock = DockStyle.Fill;
            txtOpenAiKey.Name = "txtOpenAiKey";
            txtOpenAiKey.UseSystemPasswordChar = true;
            lnkOpenAiKey.Anchor = AnchorStyles.Left;
            lnkOpenAiKey.AutoSize = true;
            lnkOpenAiKey.Name = "lnkOpenAiKey";
            lnkOpenAiKey.TabStop = true;
            lnkOpenAiKey.Text = "Get a key (OpenAI platform)";
            lnkOpenAiKey.LinkClicked += lnkOpenAiKey_LinkClicked;
            lblOpenAiModel.Anchor = AnchorStyles.Left;
            lblOpenAiModel.AutoSize = true;
            lblOpenAiModel.Name = "lblOpenAiModel";
            lblOpenAiModel.Text = "OpenAI model";
            txtOpenAiModel.Dock = DockStyle.Fill;
            txtOpenAiModel.Name = "txtOpenAiModel";
            btnTestAi.Name = "btnTestAi";
            btnTestAi.Size = new System.Drawing.Size(130, 34);
            btnTestAi.Text = "Test AI";
            btnTestAi.Click += btnTestAi_Click;
            tblAi.SetColumnSpan(lblAiStatus, 3);
            lblAiStatus.Dock = DockStyle.Fill;
            lblAiStatus.Name = "lblAiStatus";
            //
            // grpInstitute
            //
            grpInstitute.Controls.Add(tblInstitute);
            grpInstitute.Dock = DockStyle.Top;
            grpInstitute.Name = "grpInstitute";
            grpInstitute.Padding = new Padding(12, 8, 12, 8);
            grpInstitute.Size = new System.Drawing.Size(848, 130);
            grpInstitute.Text = "Institute (shown on mock tests and emails)";
            tblInstitute.ColumnCount = 2;
            tblInstitute.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tblInstitute.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 450F));
            tblInstitute.Controls.Add(lblInstitute, 0, 0);
            tblInstitute.Controls.Add(txtInstitute, 1, 0);
            tblInstitute.Controls.Add(lblSignature, 0, 1);
            tblInstitute.Controls.Add(txtSignature, 1, 1);
            tblInstitute.Dock = DockStyle.Fill;
            tblInstitute.Name = "tblInstitute";
            tblInstitute.RowCount = 2;
            tblInstitute.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblInstitute.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            lblInstitute.Anchor = AnchorStyles.Left;
            lblInstitute.AutoSize = true;
            lblInstitute.Name = "lblInstitute";
            lblInstitute.Text = "Institute name";
            txtInstitute.Dock = DockStyle.Fill;
            txtInstitute.Name = "txtInstitute";
            lblSignature.AutoSize = true;
            lblSignature.Margin = new Padding(3, 6, 3, 0);
            lblSignature.Name = "lblSignature";
            lblSignature.Text = "Email signature";
            txtSignature.Dock = DockStyle.Fill;
            txtSignature.Multiline = true;
            txtSignature.Name = "txtSignature";
            //
            // grpAccount
            //
            grpAccount.Controls.Add(btnChangePassword);
            grpAccount.Dock = DockStyle.Top;
            grpAccount.Name = "grpAccount";
            grpAccount.Padding = new Padding(12, 8, 12, 8);
            grpAccount.Size = new System.Drawing.Size(848, 70);
            grpAccount.Text = "Account";
            btnChangePassword.Location = new System.Drawing.Point(15, 26);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new System.Drawing.Size(160, 34);
            btnChangePassword.Text = "Change password";
            btnChangePassword.Click += btnChangePassword_Click;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(lblPath);
            pnlBottom.Controls.Add(lblSaveStatus);
            pnlBottom.Controls.Add(btnSave);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(0, 8, 0, 0);
            pnlBottom.Size = new System.Drawing.Size(860, 70);
            btnSave.Dock = DockStyle.Left;
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(140, 38);
            btnSave.Tag = "primary";
            btnSave.Text = "Save settings";
            btnSave.Click += btnSave_Click;
            lblSaveStatus.Dock = DockStyle.Top;
            lblSaveStatus.Name = "lblSaveStatus";
            lblSaveStatus.Padding = new Padding(12, 0, 0, 0);
            lblSaveStatus.Size = new System.Drawing.Size(720, 30);
            lblSaveStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblPath.Dock = DockStyle.Fill;
            lblPath.Name = "lblPath";
            lblPath.Padding = new Padding(12, 0, 0, 0);
            lblPath.Tag = "muted";
            //
            // SettingsView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(pnlScroll);
            Controls.Add(pnlBottom);
            Controls.Add(lblTitle);
            Name = "SettingsView";
            Size = new System.Drawing.Size(860, 700);
            pnlScroll.ResumeLayout(false);
            grpAccount.ResumeLayout(false);
            grpInstitute.ResumeLayout(false);
            tblInstitute.ResumeLayout(false);
            tblInstitute.PerformLayout();
            grpAi.ResumeLayout(false);
            tblAi.ResumeLayout(false);
            tblAi.PerformLayout();
            grpDb.ResumeLayout(false);
            tblDb.ResumeLayout(false);
            tblDb.PerformLayout();
            flpAuth.ResumeLayout(false);
            flpAuth.PerformLayout();
            flpDbButtons.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Panel pnlScroll;
        private GroupBox grpAccount;
        private Button btnChangePassword;
        private GroupBox grpInstitute;
        private TableLayoutPanel tblInstitute;
        private Label lblInstitute;
        private TextBox txtInstitute;
        private Label lblSignature;
        private TextBox txtSignature;
        private GroupBox grpAi;
        private TableLayoutPanel tblAi;
        private Label lblProvider;
        private ComboBox cboProvider;
        private Label lblGeminiKey;
        private TextBox txtGeminiKey;
        private LinkLabel lnkGeminiKey;
        private Label lblGeminiModel;
        private TextBox txtGeminiModel;
        private Label lblOpenAiKey;
        private TextBox txtOpenAiKey;
        private LinkLabel lnkOpenAiKey;
        private Label lblOpenAiModel;
        private TextBox txtOpenAiModel;
        private Button btnTestAi;
        private Label lblAiStatus;
        private GroupBox grpDb;
        private TableLayoutPanel tblDb;
        private Label lblServer;
        private ComboBox cboServer;
        private Label lblServerHint;
        private Label lblDatabase;
        private TextBox txtDatabase;
        private Label lblAuth;
        private FlowLayoutPanel flpAuth;
        private RadioButton rdoWindows;
        private RadioButton rdoSql;
        private Label lblSqlUser;
        private TextBox txtSqlUser;
        private Label lblSqlPassword;
        private TextBox txtSqlPassword;
        private FlowLayoutPanel flpDbButtons;
        private Button btnTestDb;
        private Button btnCreateDb;
        private Label lblDbStatus;
        private Panel pnlBottom;
        private Label lblPath;
        private Label lblSaveStatus;
        private Button btnSave;
    }
}
