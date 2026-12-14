#nullable disable
namespace TestMaker.App.Views
{
    partial class MockTestView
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
            System.Windows.Forms.DataGridViewCellStyle wrapStyle = new System.Windows.Forms.DataGridViewCellStyle();
            lblTitle = new Label();
            lblSubtitle = new Label();
            flpConfig = new FlowLayoutPanel();
            lblDrive = new Label();
            cboDrive = new ComboBox();
            lblCountCaption = new Label();
            numCount = new NumericUpDown();
            lblDifficulty = new Label();
            cboDifficulty = new ComboBox();
            lblAptitude = new Label();
            numAptitude = new NumericUpDown();
            flpGenerate = new FlowLayoutPanel();
            txtExtra = new TextBox();
            btnGenerate = new Button();
            btnCancelGen = new Button();
            lblProvider = new Label();
            flpActions = new FlowLayoutPanel();
            btnLoad = new Button();
            btnSave = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            chkAnswerKey = new CheckBox();
            btnWord = new Button();
            btnPreview = new Button();
            btnPrint = new Button();
            lblCount = new Label();
            lblStatus = new Label();
            grid = new DataGridView();
            colTopic = new DataGridViewTextBoxColumn();
            colDifficulty = new DataGridViewTextBoxColumn();
            colQuestion = new DataGridViewTextBoxColumn();
            colA = new DataGridViewTextBoxColumn();
            colB = new DataGridViewTextBoxColumn();
            colC = new DataGridViewTextBoxColumn();
            colD = new DataGridViewTextBoxColumn();
            colAnswer = new DataGridViewComboBoxColumn();
            colExplanation = new DataGridViewTextBoxColumn();
            flpConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAptitude).BeginInit();
            flpGenerate.SuspendLayout();
            flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(1100, 40);
            lblTitle.Tag = "title";
            lblTitle.Text = "Mock Tests (AI)";
            //
            // lblSubtitle
            //
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(1100, 26);
            lblSubtitle.Tag = "subtitle";
            lblSubtitle.Text = "Questions are tailored to the drive's role, tech stack and job description. Always review AI questions before using them. Only drive details are sent to the AI.";
            //
            // flpConfig
            //
            flpConfig.AutoSize = true;
            flpConfig.Controls.Add(lblDrive);
            flpConfig.Controls.Add(cboDrive);
            flpConfig.Controls.Add(lblCountCaption);
            flpConfig.Controls.Add(numCount);
            flpConfig.Controls.Add(lblDifficulty);
            flpConfig.Controls.Add(cboDifficulty);
            flpConfig.Controls.Add(lblAptitude);
            flpConfig.Controls.Add(numAptitude);
            flpConfig.Dock = DockStyle.Top;
            flpConfig.Name = "flpConfig";
            flpConfig.Padding = new Padding(0, 4, 0, 0);
            lblDrive.AutoSize = true;
            lblDrive.Margin = new Padding(0, 8, 4, 0);
            lblDrive.Name = "lblDrive";
            lblDrive.Text = "Drive:";
            cboDrive.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDrive.Name = "cboDrive";
            cboDrive.Size = new System.Drawing.Size(320, 25);
            lblCountCaption.AutoSize = true;
            lblCountCaption.Margin = new Padding(16, 8, 4, 0);
            lblCountCaption.Name = "lblCountCaption";
            lblCountCaption.Text = "Questions:";
            numCount.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new System.Drawing.Size(60, 25);
            numCount.Value = new decimal(new int[] { 20, 0, 0, 0 });
            lblDifficulty.AutoSize = true;
            lblDifficulty.Margin = new Padding(16, 8, 4, 0);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Text = "Difficulty:";
            cboDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDifficulty.Name = "cboDifficulty";
            cboDifficulty.Size = new System.Drawing.Size(100, 25);
            lblAptitude.AutoSize = true;
            lblAptitude.Margin = new Padding(16, 8, 4, 0);
            lblAptitude.Name = "lblAptitude";
            lblAptitude.Text = "Aptitude %:";
            numAptitude.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            numAptitude.Name = "numAptitude";
            numAptitude.Size = new System.Drawing.Size(60, 25);
            numAptitude.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // flpGenerate
            //
            flpGenerate.AutoSize = true;
            flpGenerate.Controls.Add(txtExtra);
            flpGenerate.Controls.Add(btnGenerate);
            flpGenerate.Controls.Add(btnCancelGen);
            flpGenerate.Controls.Add(lblProvider);
            flpGenerate.Dock = DockStyle.Top;
            flpGenerate.Name = "flpGenerate";
            flpGenerate.Padding = new Padding(0, 2, 0, 6);
            txtExtra.Margin = new Padding(0, 5, 8, 3);
            txtExtra.Name = "txtExtra";
            txtExtra.PlaceholderText = "Extra instructions (optional), e.g. 'focus on OOP and SQL joins'";
            txtExtra.Size = new System.Drawing.Size(480, 25);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new System.Drawing.Size(170, 34);
            btnGenerate.Tag = "primary";
            btnGenerate.Text = "Generate with AI";
            btnGenerate.Click += btnGenerate_Click;
            btnCancelGen.Name = "btnCancelGen";
            btnCancelGen.Size = new System.Drawing.Size(80, 34);
            btnCancelGen.Text = "Cancel";
            btnCancelGen.Visible = false;
            btnCancelGen.Click += btnCancelGen_Click;
            lblProvider.AutoSize = true;
            lblProvider.Margin = new Padding(10, 10, 0, 0);
            lblProvider.Name = "lblProvider";
            lblProvider.Tag = "muted";
            //
            // flpActions
            //
            flpActions.AutoSize = true;
            flpActions.Controls.Add(btnLoad);
            flpActions.Controls.Add(btnSave);
            flpActions.Controls.Add(btnAdd);
            flpActions.Controls.Add(btnDelete);
            flpActions.Controls.Add(chkAnswerKey);
            flpActions.Controls.Add(btnWord);
            flpActions.Controls.Add(btnPreview);
            flpActions.Controls.Add(btnPrint);
            flpActions.Controls.Add(lblCount);
            flpActions.Dock = DockStyle.Top;
            flpActions.Name = "flpActions";
            flpActions.Padding = new Padding(0, 0, 0, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new System.Drawing.Size(130, 34);
            btnLoad.Text = "Load saved bank";
            btnLoad.Click += btnLoad_Click;
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(110, 34);
            btnSave.Tag = "primary";
            btnSave.Text = "Save to bank";
            btnSave.Click += btnSave_Click;
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(110, 34);
            btnAdd.Text = "Add question";
            btnAdd.Click += btnAdd_Click;
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(80, 34);
            btnDelete.Tag = "danger";
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;
            chkAnswerKey.AutoSize = true;
            chkAnswerKey.Margin = new Padding(16, 9, 8, 0);
            chkAnswerKey.Name = "chkAnswerKey";
            chkAnswerKey.Text = "Include answer key";
            btnWord.Name = "btnWord";
            btnWord.Size = new System.Drawing.Size(110, 34);
            btnWord.Text = "Export Word";
            btnWord.Click += btnWord_Click;
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new System.Drawing.Size(80, 34);
            btnPreview.Text = "Preview";
            btnPreview.Click += btnPreview_Click;
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new System.Drawing.Size(120, 34);
            btnPrint.Text = "Print / PDF";
            btnPrint.Click += btnPrint_Click;
            lblCount.AutoSize = true;
            lblCount.Margin = new Padding(12, 10, 0, 0);
            lblCount.Name = "lblCount";
            lblCount.Tag = "muted";
            //
            // lblStatus
            //
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(1100, 26);
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grid
            //
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.Columns.AddRange(new DataGridViewColumn[] { colTopic, colDifficulty, colQuestion, colA, colB, colC, colD, colAnswer, colExplanation });
            wrapStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle = wrapStyle;
            grid.Dock = DockStyle.Fill;
            grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            grid.Name = "grid";
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.DataError += grid_DataError;
            colTopic.DataPropertyName = "Topic";
            colTopic.FillWeight = 60F;
            colTopic.HeaderText = "Topic";
            colTopic.Name = "colTopic";
            colDifficulty.DataPropertyName = "Difficulty";
            colDifficulty.FillWeight = 50F;
            colDifficulty.HeaderText = "Level";
            colDifficulty.Name = "colDifficulty";
            colQuestion.DataPropertyName = "QuestionText";
            colQuestion.FillWeight = 220F;
            colQuestion.HeaderText = "Question";
            colQuestion.Name = "colQuestion";
            colA.DataPropertyName = "OptionA";
            colA.HeaderText = "A";
            colA.Name = "colA";
            colB.DataPropertyName = "OptionB";
            colB.HeaderText = "B";
            colB.Name = "colB";
            colC.DataPropertyName = "OptionC";
            colC.HeaderText = "C";
            colC.Name = "colC";
            colD.DataPropertyName = "OptionD";
            colD.HeaderText = "D";
            colD.Name = "colD";
            colAnswer.DataPropertyName = "CorrectOption";
            colAnswer.FillWeight = 40F;
            colAnswer.HeaderText = "Answer";
            colAnswer.Name = "colAnswer";
            colExplanation.DataPropertyName = "Explanation";
            colExplanation.FillWeight = 140F;
            colExplanation.HeaderText = "Explanation";
            colExplanation.Name = "colExplanation";
            //
            // MockTestView
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(grid);
            Controls.Add(lblStatus);
            Controls.Add(flpActions);
            Controls.Add(flpGenerate);
            Controls.Add(flpConfig);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Name = "MockTestView";
            Size = new System.Drawing.Size(1100, 660);
            flpConfig.ResumeLayout(false);
            flpConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAptitude).EndInit();
            flpGenerate.ResumeLayout(false);
            flpGenerate.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private FlowLayoutPanel flpConfig;
        private Label lblDrive;
        private ComboBox cboDrive;
        private Label lblCountCaption;
        private NumericUpDown numCount;
        private Label lblDifficulty;
        private ComboBox cboDifficulty;
        private Label lblAptitude;
        private NumericUpDown numAptitude;
        private FlowLayoutPanel flpGenerate;
        private TextBox txtExtra;
        private Button btnGenerate;
        private Button btnCancelGen;
        private Label lblProvider;
        private FlowLayoutPanel flpActions;
        private Button btnLoad;
        private Button btnSave;
        private Button btnAdd;
        private Button btnDelete;
        private CheckBox chkAnswerKey;
        private Button btnWord;
        private Button btnPreview;
        private Button btnPrint;
        private Label lblCount;
        private Label lblStatus;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colTopic;
        private DataGridViewTextBoxColumn colDifficulty;
        private DataGridViewTextBoxColumn colQuestion;
        private DataGridViewTextBoxColumn colA;
        private DataGridViewTextBoxColumn colB;
        private DataGridViewTextBoxColumn colC;
        private DataGridViewTextBoxColumn colD;
        private DataGridViewComboBoxColumn colAnswer;
        private DataGridViewTextBoxColumn colExplanation;
    }
}
