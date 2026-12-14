using TestMaker.Core.AI;
using TestMaker.Core.Data;
using TestMaker.Core.Services;

namespace TestMaker.App.Views;

/// <summary>
/// AI feature 2: ask the placement database in plain English.
/// The AI only sees table and column names (never student rows). The SQL it writes is checked by
/// SqlGuard and then run as the read-only database user, so it can read but never change data.
/// </summary>
public partial class AskDataView : UserControl, IRefreshable
{
    private CancellationTokenSource? _cts;

    private static readonly string[] Examples =
    {
        "How many students are there in each branch?",
        "List CSE students with CGPA above 8 and no backlogs",
        "Which students are shortlisted but not allocated a seat?",
        "Show the seating plan for the latest drive grouped by lab",
        "Which PCs are under maintenance and in which lab?",
        "Average CGPA of shortlisted students for each company",
    };

    public AskDataView()
    {
        InitializeComponent();
        Theme.Apply(this);
        cboExamples.Items.AddRange(Examples.Cast<object>().ToArray());
    }

    public void RefreshData() =>
        lblProvider.Text = $"AI: {AppServices.Settings.AiProvider}   |   Queries run as read-only user '{ReadOnlyQueryRunner.ReaderUser}' (max {ReadOnlyQueryRunner.MaxRows} rows)";

    private void cboExamples_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboExamples.SelectedItem is string example) txtQuestion.Text = example;
    }

    private async void btnAsk_Click(object? sender, EventArgs e)
    {
        string question = txtQuestion.Text.Trim();
        if (question.Length < 5) { Ui.Info(FindForm(), "Type a question about students, drives, labs or allocations."); return; }

        _cts = new CancellationTokenSource();
        SqlAnswer? answer = null;
        QueryResult? result = null;
        await Ui.RunAsync(this, lblStatus, "Asking the AI to write a query...", async () =>
        {
            var service = new TextToSqlService(AppServices.CreateLlm());
            (answer, result) = await service.AskAsync(question, _cts.Token);
        }, btnAsk, btnRun);
        _cts.Dispose();
        _cts = null;

        if (answer != null) txtSql.Text = answer.Sql;
        if (answer == null || result == null) return;
        ShowResult(result, answer.Explanation);
    }

    /// <summary>Runs the SQL in the box again (e.g. after the admin edited it). Same safeguards apply.</summary>
    private void btnRun_Click(object? sender, EventArgs e)
    {
        string sql = txtSql.Text.Trim();
        if (sql.Length == 0) return;
        if (!SqlGuard.IsSafeSelect(sql, out var reason))
        {
            Ui.SetStatus(lblStatus, "Blocked: " + reason, ok: false);
            return;
        }
        QueryResult? result = null;
        if (Ui.Try(FindForm(), () => result = ReadOnlyQueryRunner.Run(sql)) && result != null)
            ShowResult(result, "Ran the query shown above.");
    }

    private void ShowResult(QueryResult result, string explanation)
    {
        grid.DataSource = result.Table;
        foreach (DataGridViewColumn col in grid.Columns)
            if (col.ValueType == typeof(DateTime)) col.DefaultCellStyle.Format = "dd MMM yyyy";
        string rows = result.Truncated ? $"first {ReadOnlyQueryRunner.MaxRows} rows shown" : $"{result.Table.Rows.Count} row(s)";
        Ui.SetStatus(lblStatus, $"{explanation}  ({rows})");
    }

    private void btnCopySql_Click(object? sender, EventArgs e)
    {
        if (txtSql.Text.Length > 0) Clipboard.SetText(txtSql.Text);
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        if (grid.Rows.Count == 0) { Ui.Info(FindForm(), "Run a query first."); return; }
        Ui.ExportGrid(FindForm()!, grid, "Query result", "Result");
    }

    private void txtQuestion_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            btnAsk.PerformClick();
        }
    }
}
