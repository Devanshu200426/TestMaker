#nullable disable
namespace TestMaker.App.Forms
{
    partial class LoginForm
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
            components = new System.ComponentModel.Container();
            pnlBrand = new Panel();
            lblTagline = new Label();
            lblBrand = new Label();
            layout = new TableLayoutPanel();
            lblHeading = new Label();
            lblHint = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirm = new Label();
            txtConfirm = new TextBox();
            btnLogin = new Button();
            lblStatus = new Label();
            lnkSettings = new LinkLabel();
            lockTimer = new System.Windows.Forms.Timer(components);
            pnlBrand.SuspendLayout();
            layout.SuspendLayout();
            SuspendLayout();
            //
            // pnlBrand
            //
            pnlBrand.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlBrand.Controls.Add(lblTagline);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new System.Drawing.Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new System.Drawing.Size(440, 96);
            pnlBrand.TabIndex = 0;
            //
            // lblBrand
            //
            lblBrand.AutoSize = true;
            lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            lblBrand.Location = new System.Drawing.Point(26, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new System.Drawing.Size(158, 37);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "Test Maker";
            //
            // lblTagline
            //
            lblTagline.AutoSize = true;
            lblTagline.Location = new System.Drawing.Point(30, 58);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new System.Drawing.Size(250, 17);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "AI-powered placement system";
            //
            // layout
            //
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(lblHeading, 0, 0);
            layout.Controls.Add(lblHint, 0, 1);
            layout.Controls.Add(lblFullName, 0, 2);
            layout.Controls.Add(txtFullName, 0, 3);
            layout.Controls.Add(lblUsername, 0, 4);
            layout.Controls.Add(txtUsername, 0, 5);
            layout.Controls.Add(lblPassword, 0, 6);
            layout.Controls.Add(txtPassword, 0, 7);
            layout.Controls.Add(lblConfirm, 0, 8);
            layout.Controls.Add(txtConfirm, 0, 9);
            layout.Controls.Add(btnLogin, 0, 10);
            layout.Controls.Add(lblStatus, 0, 11);
            layout.Controls.Add(lnkSettings, 0, 12);
            layout.Dock = DockStyle.Fill;
            layout.Location = new System.Drawing.Point(0, 96);
            layout.Name = "layout";
            layout.Padding = new Padding(26, 16, 26, 10);
            layout.RowCount = 13;
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.Size = new System.Drawing.Size(440, 474);
            layout.TabIndex = 1;
            //
            // lblHeading
            //
            lblHeading.AutoSize = true;
            lblHeading.Name = "lblHeading";
            lblHeading.Tag = "title";
            lblHeading.Text = "Sign in";
            //
            // lblHint
            //
            lblHint.AutoSize = true;
            lblHint.MaximumSize = new System.Drawing.Size(380, 0);
            lblHint.Margin = new Padding(3, 0, 3, 12);
            lblHint.Name = "lblHint";
            lblHint.Tag = "muted";
            lblHint.Text = "Placement cell administrators only.";
            //
            // lblFullName
            //
            lblFullName.AutoSize = true;
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Your name";
            lblFullName.Visible = false;
            //
            // txtFullName
            //
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Margin = new Padding(3, 3, 3, 10);
            txtFullName.Name = "txtFullName";
            txtFullName.TabIndex = 0;
            txtFullName.Visible = false;
            //
            // lblUsername
            //
            lblUsername.AutoSize = true;
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            //
            // txtUsername
            //
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Margin = new Padding(3, 3, 3, 10);
            txtUsername.Name = "txtUsername";
            txtUsername.TabIndex = 1;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            //
            // txtPassword
            //
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Margin = new Padding(3, 3, 3, 10);
            txtPassword.Name = "txtPassword";
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            //
            // lblConfirm
            //
            lblConfirm.AutoSize = true;
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Text = "Confirm password";
            lblConfirm.Visible = false;
            //
            // txtConfirm
            //
            txtConfirm.Dock = DockStyle.Fill;
            txtConfirm.Margin = new Padding(3, 3, 3, 10);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.TabIndex = 3;
            txtConfirm.UseSystemPasswordChar = true;
            txtConfirm.Visible = false;
            //
            // btnLogin
            //
            btnLogin.Dock = DockStyle.Fill;
            btnLogin.Margin = new Padding(3, 8, 3, 8);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(382, 38);
            btnLogin.TabIndex = 4;
            btnLogin.Tag = "primary";
            btnLogin.Text = "Sign in";
            btnLogin.Click += btnLogin_Click;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.MaximumSize = new System.Drawing.Size(380, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "";
            //
            // lnkSettings
            //
            lnkSettings.AutoSize = true;
            lnkSettings.Margin = new Padding(3, 8, 3, 0);
            lnkSettings.Name = "lnkSettings";
            lnkSettings.TabIndex = 5;
            lnkSettings.TabStop = true;
            lnkSettings.Text = "Database settings";
            lnkSettings.LinkClicked += lnkSettings_LinkClicked;
            //
            // lockTimer
            //
            lockTimer.Interval = 30000;
            lockTimer.Tick += lockTimer_Tick;
            //
            // LoginForm
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(440, 570);
            Controls.Add(layout);
            Controls.Add(pnlBrand);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test Maker - Sign in";
            Shown += LoginForm_Shown;
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlBrand;
        private Label lblBrand;
        private Label lblTagline;
        private TableLayoutPanel layout;
        private Label lblHeading;
        private Label lblHint;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private Button btnLogin;
        private Label lblStatus;
        private LinkLabel lnkSettings;
        private System.Windows.Forms.Timer lockTimer;
    }
}
