using System.Diagnostics;
using System.Globalization;
using TestMaker.Core.AI;
using TestMaker.Core.Data;
using TestMaker.Core.Export;

namespace TestMaker.App;

/// <summary>Implemented by every screen so the main window can reload it when it is shown.</summary>
internal interface IRefreshable
{
    void RefreshData();
}

/// <summary>Small helpers shared by all screens.</summary>
internal static class Ui
{
    public static void Info(IWin32Window? owner, string text) =>
        MessageBox.Show(owner, text, "Test Maker", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Warn(IWin32Window? owner, string text) =>
        MessageBox.Show(owner, text, "Test Maker", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Error(IWin32Window? owner, Exception ex) =>
        MessageBox.Show(owner, ex is LlmException or InvalidOperationException ? ex.Message : Db.Explain(ex),
            "Test Maker", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(IWin32Window? owner, string text) =>
        MessageBox.Show(owner, text, "Test Maker", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>Runs a database action and shows a friendly error if it fails. Returns false on error.</summary>
    public static bool Try(IWin32Window? owner, Action action)
    {
        try
        {
            using (new WaitCursor()) action();
            return true;
        }
        catch (Exception ex)
        {
            Error(owner, ex);
            return false;
        }
    }

    /// <summary>
    /// Runs slow work (AI calls) without freezing the window: disables the given controls,
    /// shows a status message, and reports errors.
    /// </summary>
    public static async Task<bool> RunAsync(Control owner, Label? status, string busyText, Func<Task> work, params Control[] disable)
    {
        foreach (var c in disable) c.Enabled = false;
        var oldCursor = owner.Cursor;
        owner.Cursor = Cursors.WaitCursor;
        if (status != null) { status.ForeColor = Theme.TextMuted; status.Text = busyText; }
        try
        {
            await work();
            return true;
        }
        catch (OperationCanceledException)
        {
            if (status != null) status.Text = "Cancelled.";
            return false;
        }
        catch (Exception ex)
        {
            if (status != null) { status.ForeColor = Theme.Danger; status.Text = "Failed - see message."; }
            Error(owner.FindForm(), ex);
            return false;
        }
        finally
        {
            owner.Cursor = oldCursor;
            foreach (var c in disable) c.Enabled = true;
        }
    }

    public static void SetStatus(Label label, string text, bool ok = true)
    {
        label.ForeColor = ok ? Theme.Success : Theme.Danger;
        label.Text = text;
    }

    /// <summary>Asks for a file name and writes rows as Excel (.xlsx) or CSV, based on the chosen extension.</summary>
    public static void ExportRows(IWin32Window owner, string suggestedName, string sheetName,
                                  IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Excel workbook (*.xlsx)|*.xlsx|CSV file (*.csv)|*.csv",
            FileName = SafeFileName(suggestedName),
            AddExtension = true,
            OverwritePrompt = true
        };
        if (dlg.ShowDialog(owner) != DialogResult.OK) return;
        try
        {
            if (dlg.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                CsvExporter.Write(dlg.FileName, headers, rows);
            else
                XlsxExporter.Write(dlg.FileName, sheetName, headers, rows);
            if (Confirm(owner, "Exported. Open the file now?")) OpenFile(dlg.FileName);
        }
        catch (IOException ex)
        {
            Warn(owner, "Could not write the file. Is it open in Excel?\n\n" + ex.Message);
        }
    }

    /// <summary>Exports whatever a DataGridView currently shows (visible columns, in display order).</summary>
    public static void ExportGrid(IWin32Window owner, DataGridView grid, string suggestedName, string sheetName)
    {
        var cols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
        var rows = grid.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow)
            .Select(r => (IReadOnlyList<object?>)cols.Select(c => FormatCell(r.Cells[c.Index].Value)).ToList());
        ExportRows(owner, suggestedName, sheetName, cols.Select(c => c.HeaderText).ToList(), rows.ToList());
    }

    private static object? FormatCell(object? v) => v switch
    {
        DBNull => null,
        DateTime d => d.ToString("dd MMM yyyy", CultureInfo.InvariantCulture),
        TimeSpan t => DateTime.Today.Add(t).ToString("hh:mm tt", CultureInfo.InvariantCulture),
        _ => v
    };

    public static string SafeFileName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars().Concat(new[] { '&', '#', '\'' }).ToHashSet();
        return new string(name.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
    }

    public static void OpenFile(string path) =>
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

    public static void OpenUrl(string url) =>
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

    /// <summary>Parses an optional decimal from a text box: blank = null. Returns false if text is not a number.</summary>
    public static bool TryOptionalDecimal(string text, out decimal? value)
    {
        value = null;
        text = text.Trim().TrimEnd('%');
        if (text.Length == 0) return true;
        if (decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var d))
        {
            value = d;
            return true;
        }
        return false;
    }

    public static bool TryOptionalInt(string text, out int? value)
    {
        value = null;
        text = text.Trim();
        if (text.Length == 0) return true;
        if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
        {
            value = i;
            return true;
        }
        return false;
    }

    public static string Fmt(decimal? d) => d?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
}

/// <summary>Shows the hourglass cursor for the lifetime of a using block.</summary>
internal sealed class WaitCursor : IDisposable
{
    private readonly Cursor _old = Cursor.Current;
    public WaitCursor() => Cursor.Current = Cursors.WaitCursor;
    public void Dispose() => Cursor.Current = _old;
}
