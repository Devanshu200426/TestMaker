using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.Core.Import;

public enum StudentField
{
    RollNo, FullName, Email, Phone, Branch, Cgpa, ActiveBacklogs,
    TenthPercent, TwelfthPercent, PassingYear, Timestamp
}

public class ImportIssue
{
    public int RowNumber { get; set; }       // spreadsheet row number (header = row 1)
    public string RollNo { get; set; } = "";
    public string Field { get; set; } = "";
    public string Message { get; set; } = "";
}

public class ImportPreview
{
    public List<Student> Students { get; } = new();
    public List<ImportIssue> Issues { get; } = new();
    public int RowsRead { get; set; }
    public int RowsSkipped { get; set; }
    public int DuplicatesMerged { get; set; }
}

/// <summary>
/// Turns a raw Google-Form / Excel sheet into clean Student records:
///   - guesses which column is which (editable by the user before import),
///   - cleans values ("8.5/10", "85 %", "nil", "+91 98765 43210", "Computer Science"),
///   - removes duplicate submissions (keeps the latest by Timestamp, else the last row).
/// </summary>
public static partial class StudentImporter
{
    /// <summary>Guess the column for each field from the header names.</summary>
    public static Dictionary<StudentField, int?> AutoMap(IReadOnlyList<string> headers)
    {
        var map = Enum.GetValues<StudentField>().ToDictionary(f => f, f => (int?)null);
        var keys = headers.Select(Key).ToList();

        int? Find(Func<string, bool> test)
        {
            for (int i = 0; i < keys.Count; i++)
                if (test(keys[i]) && !map.Values.Contains(i)) return i;
            return null;
        }

        map[StudentField.Timestamp] = Find(k => k.Contains("timestamp"));
        map[StudentField.Email] = Find(k => k.Contains("email") || k.Contains("mailid"));
        map[StudentField.RollNo] = Find(k => k.Contains("roll") || k.Contains("enrol") || k.Contains("registrationno")
                                             || k.Contains("admissionno") || k == "regno" || k == "studentid" || k.Contains("universityno"));
        map[StudentField.TenthPercent] = Find(k => k.Contains("10th") || k.Contains("tenth") || k.Contains("class10")
                                                   || k.Contains("highschool") || k.Contains("ssc") || k.Contains("matric")
                                                   || k.Contains("classx") && !k.Contains("classxii") || k.Contains("xth"));
        map[StudentField.TwelfthPercent] = Find(k => k.Contains("12th") || k.Contains("twelfth") || k.Contains("class12")
                                                     || k.Contains("intermediate") || k.Contains("hsc") || k.Contains("classxii") || k.Contains("xiith"));
        map[StudentField.Cgpa] = Find(k => k.Contains("cgpa") || k.Contains("gpa"));
        map[StudentField.ActiveBacklogs] = Find(k => k.Contains("backlog") || k.Contains("arrear") || k.Contains("carryover"));
        map[StudentField.PassingYear] = Find(k => k.Contains("passingyear") || k.Contains("yearofpassing") || k.Contains("passout")
                                                  || k.Contains("graduationyear") || k == "batch" || k.Contains("batchyear"));
        map[StudentField.Phone] = Find(k => k.Contains("phone") || k.Contains("mobile") || k.Contains("contact") || k.Contains("whatsapp"));
        map[StudentField.Branch] = Find(k => k.Contains("branch") || k.Contains("department") || k == "dept" || k.Contains("stream")
                                             || k.Contains("specialization") || k.Contains("specialisation"));
        map[StudentField.FullName] = Find(k => k.Contains("name") && !k.Contains("father") && !k.Contains("mother")
                                               && !k.Contains("guardian") && !k.Contains("college") && !k.Contains("company")
                                               && !k.Contains("user"));
        return map;
    }

    private static string Key(string header) => Regex.Replace(header.ToLowerInvariant(), "[^a-z0-9]", "");

    public static ImportPreview BuildPreview(TabularData table, IReadOnlyDictionary<StudentField, int?> map)
    {
        if (map.GetValueOrDefault(StudentField.RollNo) is null || map.GetValueOrDefault(StudentField.FullName) is null)
            throw new InvalidOperationException("Please choose the columns for Roll No and Name.");

        var preview = new ImportPreview { RowsRead = table.Rows.Count };
        // RollNo -> (student, timestamp, row number), used to merge duplicate submissions
        var byRoll = new Dictionary<string, (Student Student, DateTime? Stamp, int Row)>(StringComparer.OrdinalIgnoreCase);

        for (int r = 0; r < table.Rows.Count; r++)
        {
            var row = table.Rows[r];
            int rowNumber = r + 2;
            string Get(StudentField f) => map.GetValueOrDefault(f) is int i && i < row.Length ? row[i].Trim() : "";

            var issues = new List<ImportIssue>();
            void Warn(string field, string msg, string roll) =>
                issues.Add(new ImportIssue { RowNumber = rowNumber, RollNo = roll, Field = field, Message = msg });

            string roll = CleanRollNo(Get(StudentField.RollNo));
            string name = CleanName(Get(StudentField.FullName));
            if (roll.Length == 0 || name.Length == 0)
            {
                preview.RowsSkipped++;
                Warn("Row", roll.Length == 0 ? "Skipped: roll number is empty." : "Skipped: name is empty.", roll);
                preview.Issues.AddRange(issues);
                continue;
            }

            var s = new Student { RollNo = roll, FullName = name };

            // Email
            string email = Get(StudentField.Email).ToLowerInvariant();
            if (email.Length > 0)
            {
                if (MailAddress.TryCreate(email, out var addr) && addr.Host.Contains('.')) s.Email = addr.Address;
                else Warn("Email", $"'{email}' is not a valid email - left blank.", roll);
            }

            // Phone: keep the 10-digit Indian mobile number
            string phoneDigits = new string(Get(StudentField.Phone).Where(char.IsDigit).ToArray());
            if (phoneDigits.Length == 12 && phoneDigits.StartsWith("91")) phoneDigits = phoneDigits[2..];
            if (phoneDigits.Length == 11 && phoneDigits.StartsWith('0')) phoneDigits = phoneDigits[1..];
            if (phoneDigits.Length > 0)
            {
                s.Phone = phoneDigits.Length > 20 ? phoneDigits[..20] : phoneDigits;
                if (phoneDigits.Length != 10) Warn("Phone", $"'{phoneDigits}' is not 10 digits.", roll);
            }

            // Branch
            s.Branch = BranchNormalizer.Normalize(Get(StudentField.Branch));
            if (s.Branch.Length > 50) s.Branch = s.Branch[..50];
            if (s.Branch.Length == 0 && map.GetValueOrDefault(StudentField.Branch) is not null)
                Warn("Branch", "Branch is empty.", roll);

            // CGPA (0-10)
            string cgpaText = Get(StudentField.Cgpa);
            if (cgpaText.Length > 0)
            {
                var cgpa = ParseNumber(cgpaText);
                if (cgpa is >= 0 and <= 10) s.Cgpa = Math.Round(cgpa.Value, 2);
                else Warn("CGPA", $"'{cgpaText}' is not a CGPA between 0 and 10 - left blank.", roll);
            }

            // Active backlogs
            string blText = Get(StudentField.ActiveBacklogs);
            if (IsNone(blText)) s.ActiveBacklogs = 0;
            else if (ParseNumber(blText) is decimal bl && bl >= 0 && bl == Math.Floor(bl)) s.ActiveBacklogs = (int)bl;
            else Warn("Backlogs", $"'{blText}' is not a number - treated as 0.", roll);

            // 10th / 12th percentage (a CBSE 10th CGPA such as 9.2 is converted with the CBSE factor 9.5)
            s.TenthPercent = ParsePercent(Get(StudentField.TenthPercent), "10th %", roll, Warn);
            s.TwelfthPercent = ParsePercent(Get(StudentField.TwelfthPercent), "12th %", roll, Warn);

            // Passing year
            string yearText = Get(StudentField.PassingYear);
            var yearMatch = YearRegex().Match(yearText);
            if (yearMatch.Success) s.PassingYear = int.Parse(yearMatch.Value, CultureInfo.InvariantCulture);
            else if (yearText.Length > 0) Warn("Passing year", $"'{yearText}' has no year - left blank.", roll);

            DateTime? stamp = ParseTimestamp(Get(StudentField.Timestamp));

            // Duplicate submissions: keep the latest one
            if (byRoll.TryGetValue(roll, out var existing))
            {
                preview.DuplicatesMerged++;
                bool newer = stamp.HasValue && existing.Stamp.HasValue ? stamp >= existing.Stamp : true;
                if (!newer) { continue; }
                preview.Issues.RemoveAll(i => i.RollNo.Equals(roll, StringComparison.OrdinalIgnoreCase) && i.Field != "Duplicate");
                preview.Issues.Add(new ImportIssue
                {
                    RowNumber = rowNumber, RollNo = roll, Field = "Duplicate",
                    Message = $"Roll number also on row {existing.Row}; kept the {(stamp.HasValue ? "latest" : "last")} submission."
                });
            }
            byRoll[roll] = (s, stamp, rowNumber);
            preview.Issues.AddRange(issues);
        }

        preview.Students.AddRange(byRoll.Values.Select(v => v.Student).OrderBy(s => s.RollNo, NaturalComparer.Instance));
        preview.Issues.Sort((a, b) => a.RowNumber.CompareTo(b.RowNumber));
        return preview;
    }

    // ---------------- cleaning helpers ----------------

    [GeneratedRegex(@"\b(19|20)\d{2}\b")]
    private static partial Regex YearRegex();

    [GeneratedRegex(@"-?\d+(?:[.,]\d+)?")]
    private static partial Regex NumberRegex();

    private static string CleanRollNo(string raw) => Regex.Replace(raw, @"\s+", "").ToUpperInvariant().TrimEnd('.');

    private static string CleanName(string raw)
    {
        string name = Regex.Replace(raw, @"\s+", " ").Trim();
        if (name.Length > 100) name = name[..100];
        // Fix ALL CAPS or all lower-case names; leave mixed case as the student typed it
        if (name == name.ToUpperInvariant() || name == name.ToLowerInvariant())
            name = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.ToLowerInvariant());
        return name;
    }

    private static bool IsNone(string s) =>
        s.Length == 0 || s.Equals("nil", StringComparison.OrdinalIgnoreCase) || s.Equals("none", StringComparison.OrdinalIgnoreCase)
        || s.Equals("no", StringComparison.OrdinalIgnoreCase) || s.Equals("na", StringComparison.OrdinalIgnoreCase)
        || s.Equals("n/a", StringComparison.OrdinalIgnoreCase) || s == "-";

    /// <summary>First number in the text: "8.5/10" -> 8.5, "85 %" -> 85, "7,8" -> 7.8.</summary>
    public static decimal? ParseNumber(string text)
    {
        var m = NumberRegex().Match(text);
        if (!m.Success) return null;
        return decimal.TryParse(m.Value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : null;
    }

    private static decimal? ParsePercent(string text, string field, string roll, Action<string, string, string> warn)
    {
        if (text.Length == 0) return null;
        var value = ParseNumber(text);
        if (value is null || value < 0 || value > 100)
        {
            warn(field, $"'{text}' is not a percentage - left blank.", roll);
            return null;
        }
        if (value <= 10 && !text.Contains('%'))
        {
            warn(field, $"'{text}' looks like a CGPA; converted to {value * 9.5m:0.##}% (CBSE factor 9.5).", roll);
            return Math.Round(value.Value * 9.5m, 2);
        }
        return Math.Round(value.Value, 2);
    }

    private static DateTime? ParseTimestamp(string text)
    {
        if (text.Length == 0) return null;
        string[] formats = { "M/d/yyyy H:mm:ss", "d/M/yyyy H:mm:ss", "dd/MM/yyyy HH:mm:ss", "yyyy-MM-dd HH:mm:ss", "M/d/yyyy H:mm", "d/M/yyyy H:mm" };
        if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var dt)) return dt;
        if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out dt)) return dt;
        // Excel stores dates as a serial number of days since 1899-12-30
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double serial) && serial > 20000 && serial < 80000)
            return DateTime.FromOADate(serial);
        return null;
    }
}
