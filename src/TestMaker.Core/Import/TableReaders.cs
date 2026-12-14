using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace TestMaker.Core.Import;

/// <summary>A sheet of text: a header row plus data rows. Every row has Headers.Count cells.</summary>
public class TabularData
{
    public List<string> Headers { get; } = new();
    public List<string[]> Rows { get; } = new();

    public static TabularData Read(string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        return ext switch
        {
            ".csv" or ".txt" => CsvTableReader.Read(path),
            ".xlsx" or ".xlsm" => XlsxTableReader.Read(path),
            ".xls" => throw new NotSupportedException(
                "Old .xls files are not supported. Open the file in Excel and use File > Save As > Excel Workbook (.xlsx) or CSV."),
            _ => throw new NotSupportedException("Please choose a .csv or .xlsx file.")
        };
    }

    /// <summary>Builds the table from raw rows: the first non-empty row becomes the header.</summary>
    internal static TabularData FromRows(IEnumerable<List<string>> rawRows)
    {
        var table = new TabularData();
        bool haveHeader = false;
        foreach (var raw in rawRows)
        {
            if (raw.All(string.IsNullOrWhiteSpace)) continue;   // skip blank lines
            if (!haveHeader)
            {
                table.Headers.AddRange(raw.Select((h, i) => string.IsNullOrWhiteSpace(h) ? $"Column {i + 1}" : h.Trim()));
                haveHeader = true;
                continue;
            }
            var row = new string[table.Headers.Count];
            for (int i = 0; i < row.Length; i++) row[i] = i < raw.Count ? raw[i] : "";
            table.Rows.Add(row);
        }
        if (!haveHeader) throw new InvalidDataException("The file is empty.");
        return table;
    }
}

/// <summary>
/// CSV reader following RFC 4180: quoted fields, "" escapes, line breaks inside quotes.
/// Detects comma, semicolon or tab as the separator from the header line.
/// </summary>
public static class CsvTableReader
{
    public static TabularData Read(string path)
    {
        // FileShare.ReadWrite lets us read a file that is still open in Excel
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var sr = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return Parse(sr.ReadToEnd());
    }

    public static TabularData Parse(string text)
    {
        text = text.TrimStart('\uFEFF');   // byte-order mark left by some editors
        char sep = DetectSeparator(text);
        return TabularData.FromRows(ParseRows(text, sep));
    }

    private static char DetectSeparator(string text)
    {
        int end = text.IndexOf('\n');
        string firstLine = end < 0 ? text : text[..end];
        var candidates = new[] { ',', ';', '\t' };
        return candidates.OrderByDescending(c => firstLine.Count(ch => ch == c)).First();
    }

    private static IEnumerable<List<string>> ParseRows(string text, char sep)
    {
        var row = new List<string>();
        var field = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else inQuotes = false;
                }
                else field.Append(c);
            }
            else if (c == '"') inQuotes = true;
            else if (c == sep) { row.Add(field.ToString()); field.Clear(); }
            else if (c == '\r') { /* handled with \n */ }
            else if (c == '\n')
            {
                row.Add(field.ToString()); field.Clear();
                yield return row;
                row = new List<string>();
            }
            else field.Append(c);
        }

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            yield return row;
        }
    }
}

/// <summary>
/// Minimal .xlsx reader (an .xlsx file is a zip of XML parts). Reads the first worksheet,
/// resolving shared strings, inline strings, numbers and booleans. No external library needed.
/// </summary>
public static class XlsxTableReader
{
    private static readonly XNamespace S = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace Pkg = "http://schemas.openxmlformats.org/package/2006/relationships";

    public static TabularData Read(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var zip = new ZipArchive(fs, ZipArchiveMode.Read);

        var shared = ReadSharedStrings(zip);
        string sheetPath = FirstSheetPath(zip);
        var sheetEntry = zip.GetEntry(sheetPath) ?? throw new InvalidDataException("Worksheet not found in the file.");

        XDocument sheet;
        using (var s = sheetEntry.Open()) sheet = XDocument.Load(s);

        var rows = new List<List<string>>();
        foreach (var rowEl in sheet.Descendants(S + "row"))
        {
            var cells = new List<string>();
            int nextCol = 0;
            foreach (var c in rowEl.Elements(S + "c"))
            {
                int col = ColumnIndex((string?)c.Attribute("r")) ?? nextCol;
                while (cells.Count < col) cells.Add("");    // fill gaps for empty cells
                cells.Add(CellText(c, shared));
                nextCol = col + 1;
            }
            rows.Add(cells);
        }
        return TabularData.FromRows(rows);
    }

    private static List<string> ReadSharedStrings(ZipArchive zip)
    {
        var list = new List<string>();
        var entry = zip.GetEntry("xl/sharedStrings.xml");
        if (entry == null) return list;
        using var s = entry.Open();
        var doc = XDocument.Load(s);
        foreach (var si in doc.Root!.Elements(S + "si"))
            list.Add(string.Concat(si.Descendants(S + "t").Select(t => t.Value)));   // joins rich-text runs
        return list;
    }

    private static string FirstSheetPath(ZipArchive zip)
    {
        var wbEntry = zip.GetEntry("xl/workbook.xml") ?? throw new InvalidDataException("This is not a valid .xlsx file.");
        XDocument wb;
        using (var s = wbEntry.Open()) wb = XDocument.Load(s);
        var firstSheet = wb.Descendants(S + "sheet").FirstOrDefault()
                         ?? throw new InvalidDataException("The workbook has no sheets.");
        string? relId = (string?)firstSheet.Attribute(R + "id");

        var relEntry = zip.GetEntry("xl/_rels/workbook.xml.rels");
        if (relId != null && relEntry != null)
        {
            XDocument rels;
            using (var s = relEntry.Open()) rels = XDocument.Load(s);
            var target = rels.Descendants(Pkg + "Relationship")
                .FirstOrDefault(r => (string?)r.Attribute("Id") == relId)?.Attribute("Target")?.Value;
            if (target != null)
                return target.StartsWith('/') ? target.TrimStart('/') : "xl/" + target;
        }
        return "xl/worksheets/sheet1.xml";
    }

    private static string CellText(XElement c, List<string> shared)
    {
        string type = (string?)c.Attribute("t") ?? "n";
        string? v = c.Element(S + "v")?.Value;
        switch (type)
        {
            case "s":
                return int.TryParse(v, out int idx) && idx >= 0 && idx < shared.Count ? shared[idx] : "";
            case "inlineStr":
                return string.Concat(c.Descendants(S + "t").Select(t => t.Value));
            case "b":
                return v == "1" ? "TRUE" : "FALSE";
            case "str":
            case "e":
                return v ?? "";
            default:
                // Numbers: tidy floating-point noise such as 8.3000000000000007
                if (double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
                    return Math.Round(d, 6).ToString(CultureInfo.InvariantCulture);
                return v ?? "";
        }
    }

    /// <summary>"C12" -> 2 (zero-based column).</summary>
    internal static int? ColumnIndex(string? cellRef)
    {
        if (string.IsNullOrEmpty(cellRef)) return null;
        int col = 0, i = 0;
        while (i < cellRef.Length && char.IsLetter(cellRef[i]))
        {
            col = col * 26 + (char.ToUpperInvariant(cellRef[i]) - 'A' + 1);
            i++;
        }
        return i == 0 ? null : col - 1;
    }
}
