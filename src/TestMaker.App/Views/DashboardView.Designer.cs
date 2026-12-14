#nullable disable
namespace TestMaker.App.Views
{
    partial class DashboardView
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
            flpTiles = new FlowLayoutPanel();
            lblUpcoming = new Label();
            gridUpcoming = new DataGridView();
            lblNoUpcoming = new Label();
            lblSteps = new Label();
            ((System.ComponentModel.ISupportInitialize)gridUpcoming).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(900, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Dashboard";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(900, 30);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Overview of students, drives, labs and upcoming placement tests.";
            //
            // flpTiles
            //
            flpTiles.AutoSize = true;
            flpTiles.Dock = DockStyle.Top;
            flpTiles.Name = "flpTiles";
            flpTiles.Padding = new Padding(0, 8, 0, 0);
            flpTiles.Size = new System.Drawing.Size(900, 130);
            //
            // lblUpcoming
            //
            lblUpcoming.Dock = DockStyle.Top;
            lblUpcoming.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            lblUpcoming.Name = "lblUpcoming";
            lblUpcoming.Size = new System.Drawing.Size(900, 34);
            lblUpcoming.Text = "Upcoming test slots";
            lblUpcoming.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            //
            // lblNoUpcoming
            //
            lblNoUpcoming.Dock = DockStyle.Top;
            lblNoUpcoming.Name = "lblNoUpcoming";
            lblNoUpcoming.Size = new System.Drawing.Size(900, 26);
            lblNoUpcoming.Tag = "muted";
            lblNoUpcoming.Text = "No upcoming slots. Add time slots on the Seat Allocation screen.";
            //
            // gridUpcoming
            //
            gridUpcoming.AllowUserToAddRows = false;
            gridUpcoming.AllowUserToDeleteRows = false;
            gridUpcoming.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridUpcoming.Dock = DockStyle.Fill;
            gridUpcoming.Name = "gridUpcoming";
            gridUpcoming.ReadOnly = true;
            gridUpcoming.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //
            // lblSteps
            //
            lblSteps.Dock = DockStyle.Bottom;
            lblSteps.Name = "lblSteps";
            lblSteps.Padding = new Padding(0, 10, 0, 0);
            lblSteps.Size = new System.Drawing.Size(900, 44);
            lblSteps.Tag = "muted";
            lblSteps.Text = "Workflow:  1. Import students   >   2. Create a drive and shortlist   >   3. Register labs and PCs   >   4. Add slots and allocate   >   5. Export and email";
            //
            // DashboardView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(gridUpcoming);
            Controls.Add(lblNoUpcoming);
            Controls.Add(lblUpcoming);
            Controls.Add(flpTiles);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Controls.Add(lblSteps);
            Name = "DashboardView";
            Size = new System.Drawing.Size(900, 620);
            ((System.ComponentModel.ISupportInitialize)gridUpcoming).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel flpTiles;
        private Label lblUpcoming;
        private DataGridView gridUpcoming;
        private Label lblNoUpcoming;
        private Label lblSteps;
    }
}
