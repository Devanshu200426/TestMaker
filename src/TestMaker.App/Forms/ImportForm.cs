using TestMaker.Core.Data;
using TestMaker.Core.Import;

namespace TestMaker.App.Forms;

/// <summary>
/// Import wizard: pick a CSV/Excel file -> check the guessed column mapping ->
/// review cleaned rows and issues -> import (insert new, update existing by roll number).
/// </summary>
public partial class ImportForm : Form
{
    private TabularData? _table;
    private ImportPreview? _preview;
    private readonly Dictionary<StudentField, ComboBox> _combos = new();
    private bool _loading;

    private static readonly Dictionary<StudentField, string> FieldLabels = new()
    {
        [StudentField.RollNo] = "Roll number *",
        [StudentField.FullName] = "Full name *",
        [StudentField.Email] = "Email",
        [StudentField.Phone] = "Phone",
        [StudentField.Branch] = "Branch",
        [StudentField.Cgpa] = "CGPA",
        [StudentField.ActiveBacklogs] = "Active backlogs",
        [StudentField.TenthPercent] = "10th %",
        [StudentField.TwelfthPercent] = "12th %",
        [StudentField.PassingYear] = "Passing year",
        [StudentField.Timestamp] = "Form timestamp",
    };

    public ImportForm()
    {
        InitializeComponent();
        Theme.Apply(this);
        BuildMappingControls();
        btnImport.Enabled = false;
    }

    /// <summary>One label + drop-down per student field (created in code because the list comes from the data model).</summary>
    private void BuildMappingControls()
    {
        tblMap.SuspendLayout();
        tblMap.RowCount = FieldLabels.Count;
        int row = 0;
        foreach (var (field, label) in FieldLabels)
        {
            tblMap.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblMap.Controls.Add(new Label { Text = label, Anchor = AnchorStyles.Left, AutoSize = true }, 0, row);
            var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, Enabled = false };
            combo.SelectedIndexChanged += (_, _) => { if (!_loading) RebuildPreview(); };
            tblMap.Controls.Add(combo, 1, row);
            _combos[field] = combo;
            row++;
        }
        tblMap.ResumeLayout();
    }

    private void btnBrowse_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "Spreadsheets (*.csv;*.xlsx)|*.csv;*.xlsx|All files (*.*)|*.*",
            Title = "Choose the placement form responses"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using (new WaitCursor()) _table = TabularData.Read(dlg.FileName);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or NotSupportedException or System.Xml.XmlException)
        {
            Ui.Warn(this, "Could not read the file.\n\n" + ex.Message);
            return;
        }

        lblFile.Text = $"{Path.GetFileName(dlg.FileName)}  -  {_table.Rows.Count} rows, {_table.Headers.Count} columns";
        var guess = StudentImporter.AutoMap(_table.Headers);

        _loading = true;
        var items = new List<string> { "(not in file)" };
        items.AddRange(_table.Headers.Select((h, i) => $"{i + 1}. {h}"));
        foreach (var (field, combo) in _combos)
        {
            combo.Items.Clear();
            combo.Items.AddRange(items.Cast<object>().ToArray());
            combo.SelectedIndex = guess[field] is int col ? col + 1 : 0;
            combo.Enabled = true;
        }
        _loading = false;
        RebuildPreview();
    }

    private Dictionary<StudentField, int?> CurrentMap() =>
        _combos.ToDictionary(kv => kv.Key, kv => kv.Value.SelectedIndex > 0 ? kv.Value.SelectedIndex - 1 : (int?)null);

    private void RebuildPreview()
    {
        if (_table == null) return;
        var map = CurrentMap();
        if (map[StudentField.RollNo] is null || map[StudentField.FullName] is null)
        {
            _preview = null;
            gridPreview.DataSource = null;
            gridIssues.DataSource = null;
            btnImport.Enabled = false;
            Ui.SetStatus(lblSummary, "Choose the Roll number and Full name columns to continue.", ok: false);
            return;
        }

        _preview = StudentImporter.BuildPreview(_table, map);
        gridPreview.DataSource = _preview.Students;
        gridIssues.DataSource = _preview.Issues;
        tabIssues.Text = $"Issues ({_preview.Issues.Count})";
        tabPreview.Text = $"Cleaned students ({_preview.Students.Count})";

        lblSummary.ForeColor = Theme.Navy;
        lblSummary.Text = $"{_preview.RowsRead} rows read  |  {_preview.Students.Count} students ready  |  " +
                          $"{_preview.DuplicatesMerged} duplicate submission(s) merged  |  {_preview.RowsSkipped} row(s) skipped";
        btnImport.Enabled = _preview.Students.Count > 0;
    }

    private void btnImport_Click(object? sender, EventArgs e)
    {
        if (_preview == null || _preview.Students.Count == 0) return;
        (int inserted, int updated) result = default;
        if (!Ui.Try(this, () => result = StudentRepository.Upsert(_preview.Students))) return;

        Ui.Info(this, $"Import complete.\n\n{result.inserted} new student(s) added\n{result.updated} existing student(s) updated");
        DialogResult = DialogResult.OK;
        Close();
    }
}
