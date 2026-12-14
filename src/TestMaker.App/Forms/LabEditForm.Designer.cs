#nullable disable
namespace TestMaker.App.Forms
{
    partial class LabEditForm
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
            lblName = new Label();
            txtName = new TextBox();
            lblBuilding = new Label();
            txtBuilding = new TextBox();
            lblPcCount = new Label();
            numPcCount = new NumericUpDown();
            lblPrefix = new Label();
            txtPrefix = new TextBox();
            chkActive = new CheckBox();
            flpButtons = new FlowLayoutPanel();
            btnCancel = new Button();
            btnSave = new Button();
            layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPcCount).BeginInit();
            flpButtons.SuspendLayout();
            SuspendLayout();
            //
            // layout
            //
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(lblName, 0, 0);
            layout.Controls.Add(txtName, 1, 0);
            layout.Controls.Add(lblBuilding, 0, 1);
            layout.Controls.Add(txtBuilding, 1, 1);
            layout.Controls.Add(lblPcCount, 0, 2);
            layout.Controls.Add(numPcCount, 1, 2);
            layout.Controls.Add(lblPrefix, 0, 3);
            layout.Controls.Add(txtPrefix, 1, 3);
            layout.Controls.Add(chkActive, 1, 4);
            layout.Dock = DockStyle.Fill;
            layout.Name = "layout";
            layout.Padding = new Padding(16, 16, 16, 0);
            layout.RowCount = 5;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            lblName.Anchor = AnchorStyles.Left;
            lblName.AutoSize = true;
            lblName.Name = "lblName";
            lblName.Text = "Lab name *";
            txtName.Dock = DockStyle.Fill;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "e.g. CS Lab 1";
            lblBuilding.Anchor = AnchorStyles.Left;
            lblBuilding.AutoSize = true;
            lblBuilding.Name = "lblBuilding";
            lblBuilding.Text = "Building / floor";
            txtBuilding.Dock = DockStyle.Fill;
            txtBuilding.Name = "txtBuilding";
            txtBuilding.PlaceholderText = "e.g. Block B, 2nd floor";
            lblPcCount.Anchor = AnchorStyles.Left;
            lblPcCount.AutoSize = true;
            lblPcCount.Name = "lblPcCount";
            lblPcCount.Text = "Number of PCs";
            numPcCount.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numPcCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPcCount.Name = "numPcCount";
            numPcCount.Size = new System.Drawing.Size(90, 25);
            numPcCount.Value = new decimal(new int[] { 40, 0, 0, 0 });
            lblPrefix.Anchor = AnchorStyles.Left;
            lblPrefix.AutoSize = true;
            lblPrefix.Name = "lblPrefix";
            lblPrefix.Text = "PC label prefix";
            txtPrefix.Name = "txtPrefix";
            txtPrefix.Size = new System.Drawing.Size(90, 25);
            txtPrefix.Text = "PC";
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.Name = "chkActive";
            chkActive.Text = "Active (offered for allocation)";
            //
            // flpButtons
            //
            flpButtons.Controls.Add(btnCancel);
            flpButtons.Controls.Add(btnSave);
            flpButtons.Dock = DockStyle.Bottom;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;
            flpButtons.Name = "flpButtons";
            flpButtons.Padding = new Padding(12, 8, 12, 8);
            flpButtons.Size = new System.Drawing.Size(440, 56);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(90, 34);
            btnCancel.Text = "Cancel";
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(90, 34);
            btnSave.Tag = "primary";
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            //
            // LabEditForm
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(440, 270);
            Controls.Add(layout);
            Controls.Add(flpButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LabEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lab";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPcCount).EndInit();
            flpButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layout;
        private Label lblName;
        private TextBox txtName;
        private Label lblBuilding;
        private TextBox txtBuilding;
        private Label lblPcCount;
        private NumericUpDown numPcCount;
        private Label lblPrefix;
        private TextBox txtPrefix;
        private CheckBox chkActive;
        private FlowLayoutPanel flpButtons;
        private Button btnCancel;
        private Button btnSave;
    }
}
