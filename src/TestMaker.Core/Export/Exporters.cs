using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;
using TestMaker.Core.Models;

namespace TestMaker.Core.Export;

/// <summary>CSV writer. UTF-8 with BOM so Excel shows Indian names and ₹ correctly.</summary>
public static class CsvExporter
{
    public static void Write(string path, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        using var sw = new StreamWriter(path, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        sw.WriteLine(string.Join(",", headers.Select(Escape)));
        foreach (var row in rows)
            sw.WriteLine(string.Join(",", row.Select(v => Escape(Format(v)))));
    }

    internal static string Format(object? v) => v switch
    {
        null => "",
        DateTime d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString() ?? ""
    };

    private static string Escape(string s)
    {
        // Neutralise spreadsheet formulas (CSV injection) and quote when needed
        if (s.Length > 0 && "=+-@".Contains(s[0]) && !decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            s = "'" + s;
        return s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
    }
}

/// <summary>
/// Minimal .xlsx writer: one sheet, bold frozen header row, auto-filter, sensible column widths.
/// Numbers are written as numbers so the placement cell can sort and filter in Excel.
/// </summary>
public static class XlsxExporter
{
    public static void Write(string path, string sheetName, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        var data = rows.ToList();
        if (File.Exists(path)) File.Delete(path);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);

        Add(zip, "[Content_Types].xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
            "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
            "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
            "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
            "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
            "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
            "</Types>");

        Add(zip, "_rels/.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
            "</Relationships>");

        string safeName = new string(sheetName.Where(c => !"[]:*?/\\".Contains(c)).ToArray());
        if (safeName.Length == 0) safeName = "Sheet1";
        if (safeName.Length > 31) safeName = safeName[..31];

        Add(zip, "xl/workbook.xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
            $"<sheets><sheet name=\"{X(safeName)}\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");

        Add(zip, "xl/_rels/workbook.xml.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
            "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
            "</Relationships>");

        // Style 0 = normal, style 1 = bold header with light fill
        Add(zip, "xl/styles.xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
            "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" +
            "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFDCE6F2\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
            "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
            "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
            "<cellXfs count=\"2\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
            "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/></cellXfs>" +
            "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
            "</styleSheet>");

        // Column widths from the longest value (capped)
        var widths = new double[headers.Count];
        for (int c = 0; c < headers.Count; c++)
        {
            int longest = headers[c].Length;
            foreach (var row in data)
                if (c < row.Count) longest = Math.Max(longest, CsvExporter.Format(row[c]).Length);
            widths[c] = Math.Min(60, Math.Max(8, longest + 2));
        }

        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
        sb.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
        sb.Append("<cols>");
        for (int c = 0; c < widths.Length; c++)
            sb.Append($"<col min=\"{c + 1}\" max=\"{c + 1}\" width=\"{widths[c].ToString(CultureInfo.InvariantCulture)}\" customWidth=\"1\"/>");
        sb.Append("</cols><sheetData>");

        sb.Append("<row r=\"1\">");
        for (int c = 0; c < headers.Count; c++) sb.Append(InlineCell(c, 1, headers[c], style: 1));
        sb.Append("</row>");

        int r = 2;
        foreach (var row in data)
        {
            sb.Append($"<row r=\"{r}\">");
            for (int c = 0; c < row.Count && c < headers.Count; c++)
            {
                object? v = row[c];
                if (v is int or long or decimal or double or float)
                    sb.Append($"<c r=\"{Ref(c, r)}\"><v>{((IFormattable)v).ToString(null, CultureInfo.InvariantCulture)}</v></c>");
                else if (v != null)
                    sb.Append(InlineCell(c, r, CsvExporter.Format(v), style: 0));
            }
            sb.Append("</row>");
            r++;
        }
        sb.Append("</sheetData>");
        sb.Append($"<autoFilter ref=\"A1:{Ref(Math.Max(0, headers.Count - 1), Math.Max(1, r - 1))}\"/>");
        sb.Append("</worksheet>");
        Add(zip, "xl/worksheets/sheet1.xml", sb.ToString());
    }

    private static string InlineCell(int col, int row, string text, int style) =>
        $"<c r=\"{Ref(col, row)}\" t=\"inlineStr\"{(style > 0 ? $" s=\"{style}\"" : "")}><is><t xml:space=\"preserve\">{X(text)}</t></is></c>";

    public static string Ref(int col, int row)
    {
        string letters = "";
        int n = col + 1;
        while (n > 0) { int rem = (n - 1) % 26; letters = (char)('A' + rem) + letters; n = (n - 1) / 26; }
        return letters + row.ToString(CultureInfo.InvariantCulture);
    }

    internal static string X(string s) => SecurityElement.Escape(StripInvalidXmlChars(s)) ?? "";

    internal static string StripInvalidXmlChars(string s) =>
        new string(s.Where(ch => ch == '\t' || ch == '\n' || ch == '\r' || ch >= ' ').ToArray());

    internal static void Add(ZipArchive zip, string name, string content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        using var w = new StreamWriter(entry.Open(), new UTF8Encoding(false));
        w.Write(content);
    }
}

/// <summary>
/// Writes a mock test as a Word (.docx) document: header, instructions, numbered questions,
/// and optionally an answer key with explanations on a new page.
/// </summary>
public static class DocxExporter
{
    public static void WriteMockTest(string path, string title, string subtitle, IReadOnlyList<Question> questions,
                                     bool includeAnswerKey, int? minutes = null)
    {
        var body = new StringBuilder();
        body.Append(Para(title, bold: true, size: 32, center: true));
        body.Append(Para(subtitle, size: 22, center: true, color: "555555"));
        string info = $"Questions: {questions.Count}" + (minutes.HasValue ? $"     Time: {minutes} minutes" : "") +
                      "     Name: ______________________     Roll No: ______________";
        body.Append(Para(info, size: 20, spaceAfter: 240));
        body.Append(Para("Instructions: Each question has exactly one correct answer. Write the option letter (A-D) against each question number.",
                         italic: true, size: 20, spaceAfter: 240));

        for (int i = 0; i < questions.Count; i++)
        {
            var q = questions[i];
            string meta = string.Join(" | ", new[] { q.Topic, q.Difficulty }.Where(m => !string.IsNullOrWhiteSpace(m)));
            body.Append(Para($"Q{i + 1}. {q.QuestionText}" + (meta.Length > 0 ? $"   [{meta}]" : ""), bold: true, size: 22, spaceAfter: 60, keepNext: true));
            string[] letters = { "A", "B", "C", "D" };
            for (int o = 0; o < 4; o++)
                body.Append(Para($"({letters[o]}) {q.Options[o]}", size: 22, indent: 360, spaceAfter: o == 3 ? 200 : 20, keepNext: o < 3));
        }

        if (includeAnswerKey)
        {
            body.Append("<w:p><w:r><w:br w:type=\"page\"/></w:r></w:p>");
            body.Append(Para("Answer Key", bold: true, size: 28, spaceAfter: 200));
            for (int i = 0; i < questions.Count; i++)
            {
                var q = questions[i];
                body.Append(Para($"Q{i + 1}: {q.CorrectOption}", bold: true, size: 22, spaceAfter: 20));
                if (!string.IsNullOrWhiteSpace(q.Explanation))
                    body.Append(Para(q.Explanation!, size: 20, indent: 360, color: "444444", spaceAfter: 120));
            }
        }

        string document =
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>" +
            body +
            "<w:sectPr><w:pgSz w:w=\"11906\" w:h=\"16838\"/>" +                       // A4
            "<w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1134\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/>" +
            "</w:sectPr></w:body></w:document>";

        if (File.Exists(path)) File.Delete(path);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        XlsxExporter.Add(zip, "[Content_Types].xml",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
            "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
            "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
            "<Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/>" +
            "</Types>");
        XlsxExporter.Add(zip, "_rels/.rels",
            "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
            "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
            "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/>" +
            "</Relationships>");
        XlsxExporter.Add(zip, "word/document.xml", document);
    }

    private static string Para(string text, bool bold = false, bool italic = false, int size = 22, bool center = false,
                               int indent = 0, int spaceAfter = 120, string? color = null, bool keepNext = false)
    {
        var pPr = new StringBuilder("<w:pPr>");
        if (keepNext) pPr.Append("<w:keepNext/>");
        pPr.Append($"<w:spacing w:after=\"{spaceAfter}\"/>");
        if (indent > 0) pPr.Append($"<w:ind w:left=\"{indent}\"/>");
        if (center) pPr.Append("<w:jc w:val=\"center\"/>");
        pPr.Append("</w:pPr>");

        var rPr = new StringBuilder("<w:rPr><w:rFonts w:ascii=\"Calibri\" w:hAnsi=\"Calibri\" w:cs=\"Calibri\"/>");
        if (bold) rPr.Append("<w:b/>");
        if (italic) rPr.Append("<w:i/>");
        if (color != null) rPr.Append($"<w:color w:val=\"{color}\"/>");
        rPr.Append($"<w:sz w:val=\"{size}\"/></w:rPr>");

        // Keep line breaks the AI or admin typed (e.g. code snippets inside a question)
        var runs = new StringBuilder();
        var lines = text.Replace("\r\n", "\n").Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0) runs.Append($"<w:r>{rPr}<w:br/></w:r>");
            runs.Append($"<w:r>{rPr}<w:t xml:space=\"preserve\">{XlsxExporter.X(lines[i])}</w:t></w:r>");
        }
        return $"<w:p>{pPr}{runs}</w:p>";
    }
}
