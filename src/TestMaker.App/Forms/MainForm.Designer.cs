#nullable disable
namespace TestMaker.App.Forms
{
    partial class MainForm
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
            pnlNav = new Panel();
            flpNav = new FlowLayoutPanel();
            btnDashboard = new Button();
            btnStudents = new Button();
            btnDrives = new Button();
            btnLabs = new Button();
            btnAllocation = new Button();
            lblAiSection = new Label();
            btnMockTests = new Button();
            btnAskData = new Button();
            btnEmails = new Button();
            btnSettings = new Button();
            pnlUser = new Panel();
            btnLogout = new Button();
            lblUser = new Label();
            lblLogo = new Label();
            pnlContent = new Panel();
            pnlNav.SuspendLayout();
            flpNav.SuspendLayout();
            pnlUser.SuspendLayout();
            SuspendLayout();
            //
            // pnlNav
            //
            pnlNav.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            pnlNav.Controls.Add(flpNav);
            pnlNav.Controls.Add(pnlUser);
            pnlNav.Controls.Add(lblLogo);
            pnlNav.Dock = DockStyle.Left;
            pnlNav.Name = "pnlNav";
            pnlNav.Size = new System.Drawing.Size(220, 720);
            pnlNav.TabIndex = 0;
            //
            // lblLogo
            //
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new System.Drawing.Font("Segoe UI Semibold", 16F);
            lblLogo.Name = "lblLogo";
            lblLogo.Padding = new Padding(16, 0, 0, 0);
            lblLogo.Size = new System.Drawing.Size(220, 72);
            lblLogo.Text = "Test Maker";
            lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // flpNav
            //
            flpNav.Controls.Add(btnDashboard);
            flpNav.Controls.Add(btnStudents);
            flpNav.Controls.Add(btnDrives);
            flpNav.Controls.Add(btnLabs);
            flpNav.Controls.Add(btnAllocation);
            flpNav.Controls.Add(lblAiSection);
            flpNav.Controls.Add(btnMockTests);
            flpNav.Controls.Add(btnAskData);
            flpNav.Controls.Add(btnEmails);
            flpNav.Controls.Add(btnSettings);
            flpNav.Dock = DockStyle.Fill;
            flpNav.FlowDirection = FlowDirection.TopDown;
            flpNav.Name = "flpNav";
            flpNav.WrapContents = false;
            //
            // nav buttons
            //
            btnDashboard.Margin = new Padding(0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new System.Drawing.Size(220, 44);
            btnDashboard.Tag = "nav";
            btnDashboard.Text = "Dashboard";
            btnStudents.Margin = new Padding(0);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new System.Drawing.Size(220, 44);
            btnStudents.Tag = "nav";
            btnStudents.Text = "Students";
            btnDrives.Margin = new Padding(0);
            btnDrives.Name = "btnDrives";
            btnDrives.Size = new System.Drawing.Size(220, 44);
            btnDrives.Tag = "nav";
            btnDrives.Text = "Drives && Shortlist";
            btnLabs.Margin = new Padding(0);
            btnLabs.Name = "btnLabs";
            btnLabs.Size = new System.Drawing.Size(220, 44);
            btnLabs.Tag = "nav";
            btnLabs.Text = "Labs && PCs";
            btnAllocation.Margin = new Padding(0);
            btnAllocation.Name = "btnAllocation";
            btnAllocation.Size = new System.Drawing.Size(220, 44);
            btnAllocation.Tag = "nav";
            btnAllocation.Text = "Seat Allocation";
            //
            // lblAiSection
            //
            lblAiSection.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            lblAiSection.Margin = new Padding(0, 14, 0, 4);
            lblAiSection.Name = "lblAiSection";
            lblAiSection.Padding = new Padding(18, 0, 0, 0);
            lblAiSection.Size = new System.Drawing.Size(220, 20);
            lblAiSection.Text = "AI TOOLS";
            btnMockTests.Margin = new Padding(0);
            btnMockTests.Name = "btnMockTests";
            btnMockTests.Size = new System.Drawing.Size(220, 44);
            btnMockTests.Tag = "nav";
            btnMockTests.Text = "Mock Tests";
            btnAskData.Margin = new Padding(0);
            btnAskData.Name = "btnAskData";
            btnAskData.Size = new System.Drawing.Size(220, 44);
            btnAskData.Tag = "nav";
            btnAskData.Text = "Ask the Database";
            btnEmails.Margin = new Padding(0);
            btnEmails.Name = "btnEmails";
            btnEmails.Size = new System.Drawing.Size(220, 44);
            btnEmails.Tag = "nav";
            btnEmails.Text = "Student Emails";
            btnSettings.Margin = new Padding(0, 14, 0, 0);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new System.Drawing.Size(220, 44);
            btnSettings.Tag = "nav";
            btnSettings.Text = "Settings";
            //
            // pnlUser
            //
            pnlUser.Controls.Add(lblUser);
            pnlUser.Controls.Add(btnLogout);
            pnlUser.Dock = DockStyle.Bottom;
            pnlUser.Name = "pnlUser";
            pnlUser.Padding = new Padding(16, 8, 16, 12);
            pnlUser.Size = new System.Drawing.Size(220, 100);
            //
            // lblUser
            //
            lblUser.Dock = DockStyle.Fill;
            lblUser.Name = "lblUser";
            lblUser.Text = "Signed in as";
            //
            // btnLogout
            //
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(188, 34);
            btnLogout.Text = "Sign out";
            btnLogout.Click += btnLogout_Click;
            //
            // pnlContent
            //
            pnlContent.BackColor = System.Drawing.Color.White;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(24, 16, 24, 16);
            pnlContent.TabIndex = 1;
            //
            // MainForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1280, 760);
            Controls.Add(pnlContent);
            Controls.Add(pnlNav);
            MinimumSize = new System.Drawing.Size(1100, 680);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Test Maker - AI-powered placement system";
            WindowState = FormWindowState.Maximized;
            Shown += MainForm_Shown;
            pnlNav.ResumeLayout(false);
            flpNav.ResumeLayout(false);
            pnlUser.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlNav;
        private Label lblLogo;
        private FlowLayoutPanel flpNav;
        private Button btnDashboard;
        private Button btnStudents;
        private Button btnDrives;
        private Button btnLabs;
        private Button btnAllocation;
        private Label lblAiSection;
        private Button btnMockTests;
        private Button btnAskData;
        private Button btnEmails;
        private Button btnSettings;
        private Panel pnlUser;
        private Label lblUser;
        private Button btnLogout;
        private Panel pnlContent;
    }
}
