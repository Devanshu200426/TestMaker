using System.Drawing.Printing;
using TestMaker.Core.Models;

namespace TestMaker.App;

/// <summary>
/// Prints a mock test (optionally with answer key). Choosing the "Microsoft Print to PDF" printer
/// saves it as a PDF - no extra library needed. Each question is kept together on one page.
/// </summary>
internal sealed class MockTestPrinter : IDisposable
{
    private sealed record Block(string Text, Font Font, float Indent, float SpaceAfter, bool PageBreakBefore = false);

    private readonly List<Block> _blocks = new();
    private readonly PrintDocument _doc = new();
    private readonly Font _title = new("Segoe UI Semibold", 16F);
    private readonly Font _small = new("Segoe UI", 9F);
    private readonly Font _body = new("Segoe UI", 10.5F);
    private readonly Font _bold = new("Segoe UI Semibold", 10.5F);
    private int _next;
    private int _page;

    public MockTestPrinter(string title, string subtitle, IReadOnlyList<Question> questions, bool includeAnswerKey)
    {
        _blocks.Add(new Block(title, _title, 0, 2));
        _blocks.Add(new Block(subtitle, _small, 0, 10));
        _blocks.Add(new Block($"Questions: {questions.Count}        Name: ______________________        Roll No: ______________", _body, 0, 8));
        _blocks.Add(new Block("Each question has exactly one correct answer. Write the option letter (A-D) against each question number.", _small, 0, 14));

        for (int i = 0; i < questions.Count; i++)
        {
            var q = questions[i];
            string text = $"Q{i + 1}. {q.QuestionText}\n" +
                          $"     (A) {q.OptionA}\n     (B) {q.OptionB}\n     (C) {q.OptionC}\n     (D) {q.OptionD}";
            _blocks.Add(new Block(text, _body, 0, 12));
        }

        if (includeAnswerKey)
        {
            _blocks.Add(new Block("Answer Key", _title, 0, 10, PageBreakBefore: true));
            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                string text = $"Q{i + 1}: {q.CorrectOption}" + (string.IsNullOrWhiteSpace(q.Explanation) ? "" : $"   -   {q.Explanation}");
                _blocks.Add(new Block(text, _body, 0, 6));
            }
        }

        _doc.DocumentName = title;
        _doc.BeginPrint += (_, _) => { _next = 0; _page = 0; };
        _doc.PrintPage += OnPrintPage;
    }

    /// <summary>Lets the user pick a printer (e.g. "Microsoft Print to PDF") and prints.</summary>
    public void Print(IWin32Window owner)
    {
        using var dlg = new PrintDialog { Document = _doc, UseEXDialog = true, AllowSomePages = false };
        if (dlg.ShowDialog(owner) == DialogResult.OK) _doc.Print();
    }

    public void Preview(IWin32Window owner)
    {
        using var dlg = new PrintPreviewDialog { Document = _doc, Width = 1000, Height = 800 };
        dlg.ShowDialog(owner);
    }

    private void OnPrintPage(object? sender, PrintPageEventArgs e)
    {
        var g = e.Graphics!;
        var area = e.MarginBounds;
        float y = area.Top;
        _page++;

        while (_next < _blocks.Count)
        {
            var b = _blocks[_next];
            if (b.PageBreakBefore && y > area.Top)
            {
                e.HasMorePages = true;
                DrawFooter(g, area);
                return;
            }

            float width = area.Width - b.Indent;
            var size = g.MeasureString(b.Text, b.Font, (int)width);
            if (y + size.Height > area.Bottom && y > area.Top)
            {
                e.HasMorePages = true;     // block does not fit: continue on the next page
                DrawFooter(g, area);
                return;
            }
            g.DrawString(b.Text, b.Font, Brushes.Black, new RectangleF(area.Left + b.Indent, y, width, size.Height));
            y += size.Height + b.SpaceAfter;
            _next++;
        }
        DrawFooter(g, area);
        e.HasMorePages = false;
    }

    private void DrawFooter(Graphics g, Rectangle area) =>
        g.DrawString($"Page {_page}", _small, Brushes.Gray, area.Right - 60, area.Bottom + 10);

    public void Dispose()
    {
        _doc.Dispose();
        _title.Dispose();
        _small.Dispose();
        _body.Dispose();
        _bold.Dispose();
    }
}
