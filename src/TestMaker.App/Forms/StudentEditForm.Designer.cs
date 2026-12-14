#nullable disable
namespace TestMaker.App.Forms
{
    partial class StudentEditForm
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
            lblRoll = new Label();
            txtRoll = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblBranch = new Label();
            cboBranch = new ComboBox();
            lblCgpa = new Label();
            txtCgpa = new TextBox();
            lblBacklogs = new Label();
            numBacklogs = new NumericUpDown();
            lblTenth = new Label();
            txtTenth = new TextBox();
            lblTwelfth = new Label();
            txtTwelfth = new TextBox();
            lblYear = new Label();
            txtYear = new TextBox();
            flpButtons = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBacklogs).BeginInit();
            flpButtons.SuspendLayout();
            SuspendLayout();
            //
            // layout
            //
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(lblRoll, 0, 0);
            layout.Controls.Add(txtRoll, 1, 0);
            layout.Controls.Add(lblName, 0, 1);
            layout.Controls.Add(txtName, 1, 1);
            layout.Controls.Add(lblEmail, 0, 2);
            layout.Controls.Add(txtEmail, 1, 2);
            layout.Controls.Add(lblPhone, 0, 3);
            layout.Controls.Add(txtPhone, 1, 3);
            layout.Controls.Add(lblBranch, 0, 4);
            layout.Controls.Add(cboBranch, 1, 4);
            layout.Controls.Add(lblCgpa, 0, 5);
            layout.Controls.Add(txtCgpa, 1, 5);
            layout.Controls.Add(lblBacklogs, 0, 6);
            layout.Controls.Add(numBacklogs, 1, 6);
            layout.Controls.Add(lblTenth, 0, 7);
            layout.Controls.Add(txtTenth, 1, 7);
            layout.Controls.Add(lblTwelfth, 0, 8);
            layout.Controls.Add(txtTwelfth, 1, 8);
            layout.Controls.Add(lblYear, 0, 9);
            layout.Controls.Add(txtYear, 1, 9);
            layout.Dock = DockStyle.Fill;
            layout.Name = "layout";
            layout.Padding = new Padding(16, 16, 16, 0);
            layout.RowCount = 10;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            //
            // labels
            //
            lblRoll.Anchor = AnchorStyles.Left;
            lblRoll.AutoSize = true;
            lblRoll.Name = "lblRoll";
            lblRoll.Text = "Roll number *";
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Name = "lblName";
            lblName.Text = "Full name *";
            lblEmail.Anchor = AnchorStyles.Left;
            lblEmail.AutoSize = true;
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            lblPhone.Anchor = AnchorStyles.Left;
            lblPhone.AutoSize = true;
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Phone";
            lblBranch.Anchor = AnchorStyles.Left;
            lblBranch.AutoSize = true;
            lblBranch.Name = "lblBranch";
            lblBranch.Text = "Branch";
            lblCgpa.Anchor = AnchorStyles.Left;
            lblCgpa.AutoSize = true;
            lblCgpa.Name = "lblCgpa";
            lblCgpa.Text = "CGPA (0-10)";
            lblBacklogs.Anchor = AnchorStyles.Left;
            lblBacklogs.AutoSize = true;
            lblBacklogs.Name = "lblBacklogs";
            lblBacklogs.Text = "Active backlogs";
            lblTenth.Anchor = AnchorStyles.Left;
            lblTenth.AutoSize = true;
            lblTenth.Name = "lblTenth";
            lblTenth.Text = "10th %";
            lblTwelfth.Anchor = AnchorStyles.Left;
            lblTwelfth.AutoSize = true;
            lblTwelfth.Name = "lblTwelfth";
            lblTwelfth.Text = "12th %";
            lblYear.Anchor = AnchorStyles.Left;
            lblYear.AutoSize = true;
            lblYear.Name = "lblYear";
            lblYear.Text = "Passing year";
            //
            // inputs
            //
            txtRoll.Dock = DockStyle.Fill;
            txtRoll.Name = "txtRoll";
            txtName.Dock = DockStyle.Fill;
            txtName.Name = "txtName";
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Name = "txtEmail";
            txtPhone.Dock = DockStyle.Fill;
            txtPhone.Name = "txtPhone";
            cboBranch.Dock = DockStyle.Fill;
            cboBranch.Name = "cboBranch";
            txtCgpa.Name = "txtCgpa";
            txtCgpa.Size = new System.Drawing.Size(90, 25);
            numBacklogs.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numBacklogs.Name = "numBacklogs";
            numBacklogs.Size = new System.Drawing.Size(90, 25);
            txtTenth.Name = "txtTenth";
            txtTenth.Size = new System.Drawing.Size(90, 25);
            txtTwelfth.Name = "txtTwelfth";
            txtTwelfth.Size = new System.Drawing.Size(90, 25);
            txtYear.Name = "txtYear";
            txtYear.Size = new System.Drawing.Size(90, 25);
            //
            // flpButtons
            //
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Controls.Add(btnSave);
            flpButtons.Dock = DockStyle.Bottom;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(12, 8, 12, 8);
            flpButtons.Size = new System.Drawing.Size(460, 56);
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(90, 34);
            btnCancel.Text = "Cancel";
            //
            // btnSave
            //
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(90, 34);
            btnSave.Tag = "primary";
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            //
            // StudentEditForm
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(460, 450);
            Controls.Add(layout);
            Controls.Add(flpButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Student";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBacklogs).EndInit();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layout;
        private Label lblRoll;
        private TextBox txtRoll;
        private Label lblName;
        private TextBox txtName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblBranch;
        private ComboBox cboBranch;
        private Label lblCgpa;
        private TextBox txtCgpa;
        private Label lblBacklogs;
        private NumericUpDown numBacklogs;
        private Label lblTenth;
        private TextBox txtTenth;
        private Label lblTwelfth;
        private TextBox txtTwelfth;
        private Label lblYear;
        private TextBox txtYear;
        private FlowLayoutPanel flpButtons;
        private Button btnCancel;
        private Button btnSave;
    }
}
