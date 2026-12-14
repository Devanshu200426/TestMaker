#nullable disable
namespace TestMaker.App.Views
{
    partial class AllocationView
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
            lblNoDrives = new Label();
            lblCapacity = new Label();
            split = new SplitContainer();
            grpSlots = new GroupBox();
            lstSlots = new ListBox();
            btnRemoveSlot = new Button();
            tblSlotInput = new TableLayoutPanel();
            dtpSlotDate = new DateTimePicker();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            btnAddSlot = new Button();
            grpLabs = new GroupBox();
            clbLabs = new CheckedListBox();
            grpAllocate = new GroupBox();
            btnClear = new Button();
            btnAllocate = new Button();
            cboOrder = new ComboBox();
            lblOrder = new Label();
            tabs = new TabControl();
            tabPlan = new TabPage();
            gridPlan = new DataGridView();
            colRoll = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colBranch = new DataGridViewTextBoxColumn();
            colLab = new DataGridViewTextBoxColumn();
            colPc = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colStart = new DataGridViewTextBoxColumn();
            colEnd = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            tabUnallocated = new TabPage();
            gridUnallocated = new DataGridView();
            pnlResultTop = new Panel();
            lblSummary = new Label();
            btnExport = new Button();
            flpDrive.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            grpSlots.SuspendLayout();
            tblSlotInput.SuspendLayout();
            grpLabs.SuspendLayout();
            grpAllocate.SuspendLayout();
            tabs.SuspendLayout();
            tabPlan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridPlan).BeginInit();
            tabUnallocated.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridUnallocated).BeginInit();
            pnlResultTop.SuspendLayout();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1100, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Seat Allocation";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(1100, 26);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Each shortlisted student gets exactly one PC in one time slot. PCs under maintenance and seats booked by other drives are skipped.";
            //
            // flpDrive
            //
            flpDrive.AutoSize = true;
            flpDrive.Controls.Add(lblDrive);
            flpDrive.Controls.Add(cboDrive);
            flpDrive.Controls.Add(lblNoDrives);
            flpDrive.Controls.Add(lblCapacity);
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
            lblNoDrives.AutoSize = true;
            lblNoDrives.Margin = new Padding(10, 8, 0, 0);
            lblNoDrives.Name = "lblNoDrives";
            lblNoDrives.Tag = "muted";
            lblNoDrives.Text = "Create a drive first on the Drives & Shortlist screen.";
            lblNoDrives.UseMnemonic = false;
            lblNoDrives.Visible = false;
            lblCapacity.AutoSize = true;
            lblCapacity.Margin = new Padding(16, 8, 0, 0);
            lblCapacity.Name = "lblCapacity";
            //
            // split
            //
            split.Dock = DockStyle.Fill;
            split.FixedPanel = FixedPanel.Panel1;
            split.Name = "split";
            split.Panel1.Controls.Add(grpLabs);
            split.Panel1.Controls.Add(grpAllocate);
            split.Panel1.Controls.Add(grpSlots);
            split.Panel1.Padding = new Padding(0, 0, 8, 0);
            split.Panel2.Controls.Add(tabs);
            split.Panel2.Controls.Add(pnlResultTop);
            split.Panel2.Padding = new Padding(8, 0, 0, 0);
            split.Size = new System.Drawing.Size(1100, 560);
            split.SplitterDistance = 380;
            //
            // grpSlots
            //
            grpSlots.Controls.Add(lstSlots);
            grpSlots.Controls.Add(btnRemoveSlot);
            grpSlots.Controls.Add(tblSlotInput);
            grpSlots.Dock = DockStyle.Top;
            grpSlots.Name = "grpSlots";
            grpSlots.Padding = new Padding(8);
            grpSlots.Size = new System.Drawing.Size(372, 250);
            grpSlots.Text = "1. Time slots for this drive";
            //
            // tblSlotInput
            //
            tblSlotInput.ColumnCount = 4;
            tblSlotInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblSlotInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblSlotInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblSlotInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tblSlotInput.Controls.Add(dtpSlotDate, 0, 0);
            tblSlotInput.Controls.Add(dtpStart, 1, 0);
            tblSlotInput.Controls.Add(dtpEnd, 2, 0);
            tblSlotInput.Controls.Add(btnAddSlot, 3, 0);
            tblSlotInput.Dock = DockStyle.Top;
            tblSlotInput.Name = "tblSlotInput";
            tblSlotInput.RowCount = 1;
            tblSlotInput.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblSlotInput.Size = new System.Drawing.Size(356, 40);
            dtpSlotDate.CustomFormat = "dd MMM yyyy";
            dtpSlotDate.Dock = DockStyle.Fill;
            dtpSlotDate.Format = DateTimePickerFormat.Custom;
            dtpSlotDate.Name = "dtpSlotDate";
            dtpStart.CustomFormat = "hh:mm tt";
            dtpStart.Dock = DockStyle.Fill;
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Name = "dtpStart";
            dtpStart.ShowUpDown = true;
            dtpEnd.CustomFormat = "hh:mm tt";
            dtpEnd.Dock = DockStyle.Fill;
            dtpEnd.Format = DateTimePickerFormat.Custom;
            dtpEnd.Name = "dtpEnd";
            dtpEnd.ShowUpDown = true;
            btnAddSlot.Dock = DockStyle.Fill;
            btnAddSlot.Name = "btnAddSlot";
            btnAddSlot.Text = "Add";
            btnAddSlot.Click += btnAddSlot_Click;
            //
            // lstSlots
            //
            lstSlots.Dock = DockStyle.Fill;
            lstSlots.IntegralHeight = false;
            lstSlots.Name = "lstSlots";
            //
            // btnRemoveSlot
            //
            btnRemoveSlot.Dock = DockStyle.Bottom;
            btnRemoveSlot.Name = "btnRemoveSlot";
            btnRemoveSlot.Size = new System.Drawing.Size(356, 32);
            btnRemoveSlot.Tag = "danger";
            btnRemoveSlot.Text = "Remove selected slot";
            btnRemoveSlot.Click += btnRemoveSlot_Click;
            //
            // grpLabs
            //
            grpLabs.Controls.Add(clbLabs);
            grpLabs.Dock = DockStyle.Fill;
            grpLabs.Name = "grpLabs";
            grpLabs.Padding = new Padding(8);
            grpLabs.Text = "2. Labs to use";
            clbLabs.CheckOnClick = true;
            clbLabs.Dock = DockStyle.Fill;
            clbLabs.IntegralHeight = false;
            clbLabs.Name = "clbLabs";
            clbLabs.ItemCheck += clbLabs_ItemCheck;
            //
            // grpAllocate
            //
            grpAllocate.Controls.Add(btnClear);
            grpAllocate.Controls.Add(btnAllocate);
            grpAllocate.Controls.Add(cboOrder);
            grpAllocate.Controls.Add(lblOrder);
            grpAllocate.Dock = DockStyle.Bottom;
            grpAllocate.Name = "grpAllocate";
            grpAllocate.Padding = new Padding(8);
            grpAllocate.Size = new System.Drawing.Size(372, 170);
            grpAllocate.Text = "3. Allocate";
            lblOrder.Dock = DockStyle.Top;
            lblOrder.Name = "lblOrder";
            lblOrder.Size = new System.Drawing.Size(356, 22);
            lblOrder.Text = "Seating order";
            cboOrder.Dock = DockStyle.Top;
            cboOrder.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrder.Name = "cboOrder";
            btnAllocate.Dock = DockStyle.Bottom;
            btnAllocate.Name = "btnAllocate";
            btnAllocate.Size = new System.Drawing.Size(356, 42);
            btnAllocate.Tag = "primary";
            btnAllocate.Text = "Allocate seats";
            btnAllocate.Click += btnAllocate_Click;
            btnClear.Dock = DockStyle.Bottom;
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(356, 32);
            btnClear.Tag = "danger";
            btnClear.Text = "Clear allocation";
            btnClear.Click += btnClear_Click;
            //
            // pnlResultTop
            //
            pnlResultTop.Controls.Add(lblSummary);
            pnlResultTop.Controls.Add(btnExport);
            pnlResultTop.Dock = DockStyle.Top;
            pnlResultTop.Name = "pnlResultTop";
            pnlResultTop.Padding = new Padding(0, 0, 0, 6);
            pnlResultTop.Size = new System.Drawing.Size(700, 44);
            lblSummary.Dock = DockStyle.Fill;
            lblSummary.Name = "lblSummary";
            lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btnExport.Dock = DockStyle.Right;
            btnExport.Name = "btnExport";
            btnExport.Size = new System.Drawing.Size(150, 38);
            btnExport.Text = "Export Excel / CSV";
            btnExport.Click += btnExport_Click;
            //
            // tabs
            //
            tabs.Controls.Add(tabPlan);
            tabs.Controls.Add(tabUnallocated);
            tabs.Dock = DockStyle.Fill;
            tabs.Name = "tabs";
            tabPlan.Controls.Add(gridPlan);
            tabPlan.Name = "tabPlan";
            tabPlan.Text = "Seating plan";
            tabUnallocated.Controls.Add(gridUnallocated);
            tabUnallocated.Name = "tabUnallocated";
            tabUnallocated.Text = "Not allocated";
            //
            // gridPlan
            //
            gridPlan.AllowUserToAddRows = false;
            gridPlan.AllowUserToDeleteRows = false;
            gridPlan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPlan.Columns.AddRange(new DataGridViewColumn[] { colRoll, colName, colBranch, colLab, colPc, colDate, colStart, colEnd, colEmail });
            gridPlan.Dock = DockStyle.Fill;
            gridPlan.Name = "gridPlan";
            gridPlan.ReadOnly = true;
            gridPlan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            colRoll.DataPropertyName = "RollNo";
            colRoll.FillWeight = 110F;
            colRoll.HeaderText = "Roll No";
            colRoll.Name = "colRoll";
            colName.DataPropertyName = "StudentName";
            colName.FillWeight = 140F;
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colBranch.DataPropertyName = "Branch";
            colBranch.FillWeight = 60F;
            colBranch.HeaderText = "Branch";
            colBranch.Name = "colBranch";
            colLab.DataPropertyName = "LabName";
            colLab.FillWeight = 80F;
            colLab.HeaderText = "Lab";
            colLab.Name = "colLab";
            colPc.DataPropertyName = "PcLabel";
            colPc.FillWeight = 50F;
            colPc.HeaderText = "PC";
            colPc.Name = "colPc";
            colDate.DataPropertyName = "DateText";
            colDate.FillWeight = 80F;
            colDate.HeaderText = "Date";
            colDate.Name = "colDate";
            colStart.DataPropertyName = "StartText";
            colStart.FillWeight = 60F;
            colStart.HeaderText = "Start";
            colStart.Name = "colStart";
            colEnd.DataPropertyName = "EndText";
            colEnd.FillWeight = 60F;
            colEnd.HeaderText = "End";
            colEnd.Name = "colEnd";
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 140F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            //
            // gridUnallocated
            //
            gridUnallocated.AllowUserToAddRows = false;
            gridUnallocated.AllowUserToDeleteRows = false;
            gridUnallocated.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridUnallocated.Dock = DockStyle.Fill;
            gridUnallocated.Name = "gridUnallocated";
            gridUnallocated.ReadOnly = true;
            gridUnallocated.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //
            // AllocationView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(split);
            Controls.Add(flpDrive);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "AllocationView";
            Size = new System.Drawing.Size(1100, 660);
            flpDrive.ResumeLayout(false);
            flpDrive.PerformLayout();
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            grpSlots.ResumeLayout(false);
            tblSlotInput.ResumeLayout(false);
            grpLabs.ResumeLayout(false);
            grpAllocate.ResumeLayout(false);
            tabs.ResumeLayout(false);
            tabPlan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridPlan).EndInit();
            tabUnallocated.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridUnallocated).EndInit();
            pnlResultTop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel flpDrive;
        private Label lblDrive;
        private ComboBox cboDrive;
        private Label lblNoDrives;
        private Label lblCapacity;
        private SplitContainer split;
        private GroupBox grpSlots;
        private ListBox lstSlots;
        private Button btnRemoveSlot;
        private TableLayoutPanel tblSlotInput;
        private DateTimePicker dtpSlotDate;
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Button btnAddSlot;
        private GroupBox grpLabs;
        private CheckedListBox clbLabs;
        private GroupBox grpAllocate;
        private Button btnClear;
        private Button btnAllocate;
        private ComboBox cboOrder;
        private Label lblOrder;
        private TabControl tabs;
        private TabPage tabPlan;
        private DataGridView gridPlan;
        private DataGridViewTextBoxColumn colRoll;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colBranch;
        private DataGridViewTextBoxColumn colLab;
        private DataGridViewTextBoxColumn colPc;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colStart;
        private DataGridViewTextBoxColumn colEnd;
        private DataGridViewTextBoxColumn colEmail;
        private TabPage tabUnallocated;
        private DataGridView gridUnallocated;
        private Panel pnlResultTop;
        private Label lblSummary;
        private Button btnExport;
    }
}
