using System.Text.RegularExpressions;
using TestMaker.Core.Models;

namespace TestMaker.Core.Services;

/// <summary>
/// Fills an email template for each allocated student.
/// The AI only ever writes the TEMPLATE (with placeholders such as {Name} and {Lab});
/// student details are filled in here, on the local machine, so no student data is sent to the AI.
/// </summary>
public static partial class EmailComposer
{
    public static readonly string[] Placeholders =
    {
        "{Name}", "{FirstName}", "{RollNo}", "{Branch}", "{Company}", "{Role}",
        "{Lab}", "{PC}", "{Date}", "{StartTime}", "{EndTime}", "{Signature}"
    };

    /// <summary>Placeholders every schedule email must contain, or students won't know where to go.</summary>
    public static readonly string[] Required = { "{Lab}", "{PC}", "{Date}", "{StartTime}" };

    public static EmailTemplate DefaultTemplate => new()
    {
        Subject = "{Company} placement test - your lab and time slot",
        Body =
            "Dear {FirstName},\r\n\r\n" +
            "You have been shortlisted for the {Company} {Role} placement test. Your seat details are below:\r\n\r\n" +
            "    Roll No : {RollNo}\r\n" +
            "    Date    : {Date}\r\n" +
            "    Time    : {StartTime} to {EndTime}\r\n" +
            "    Lab     : {Lab}\r\n" +
            "    PC      : {PC}\r\n\r\n" +
            "Please report 15 minutes before your slot with your college ID card. " +
            "Mobile phones are not allowed inside the lab. Sit only at the PC allotted to you.\r\n\r\n" +
            "All the best!\r\n\r\n" +
            "{Signature}"
    };

    [GeneratedRegex(@"\{[A-Za-z]+\}")]
    private static partial Regex Token();

    /// <summary>Placeholders in the template that the app does not recognise (likely typos).</summary>
    public static List<string> UnknownPlaceholders(EmailTemplate t) =>
        Token().Matches(t.Subject + "\n" + t.Body)
            .Select(m => m.Value)
            .Where(v => !Placeholders.Contains(v, StringComparer.Ordinal))
            .Distinct()
            .ToList();

    public static List<string> MissingRequired(EmailTemplate t) =>
        Required.Where(r => !(t.Subject + t.Body).Contains(r, StringComparison.Ordinal)).ToList();

    public static EmailDraft Compose(EmailTemplate t, AllocationDetail a, Drive d, string signature)
    {
        string first = a.StudentName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? a.StudentName;
        var values = new Dictionary<string, string>
        {
            ["{Name}"] = a.StudentName,
            ["{FirstName}"] = first,
            ["{RollNo}"] = a.RollNo,
            ["{Branch}"] = a.Branch,
            ["{Company}"] = d.CompanyName,
            ["{Role}"] = d.JobRole ?? "",
            ["{Lab}"] = a.LabName,
            ["{PC}"] = a.PcLabel,
            ["{Date}"] = a.SlotDate.ToString("dddd, dd MMM yyyy"),
            ["{StartTime}"] = a.StartText,
            ["{EndTime}"] = a.EndText,
            ["{Signature}"] = signature,
        };

        string Fill(string text)
        {
            // When the drive has no job role, drop the placeholder together with its leading space
            if (string.IsNullOrWhiteSpace(d.JobRole)) text = text.Replace(" {Role}", "", StringComparison.Ordinal);
            foreach (var kv in values) text = text.Replace(kv.Key, kv.Value, StringComparison.Ordinal);
            return text;
        }

        return new EmailDraft
        {
            RollNo = a.RollNo,
            StudentName = a.StudentName,
            To = a.Email,
            Subject = Fill(t.Subject),
            Body = Fill(t.Body)
        };
    }
}
