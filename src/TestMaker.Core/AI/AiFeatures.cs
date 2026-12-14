using System.Text.Json;
using TestMaker.Core.Data;
using TestMaker.Core.Models;
using TestMaker.Core.Services;

namespace TestMaker.Core.AI;

// ===================== 1. Mock test generation =====================

public class MockTestRequest
{
    public string CompanyName { get; set; } = "";
    public string? JobRole { get; set; }
    public string? TechStack { get; set; }
    public string? JobDescription { get; set; }
    public int QuestionCount { get; set; } = 20;
    public string Difficulty { get; set; } = "Mixed";        // Easy / Medium / Hard / Mixed
    public int AptitudePercent { get; set; } = 30;           // rest is technical
    public string? ExtraInstructions { get; set; }
}

public class MockTestGenerator
{
    private readonly ILlmClient _llm;
    public MockTestGenerator(ILlmClient llm) => _llm = llm;

    private const string System =
        "You are an experienced campus-placement test setter in India. You write accurate multiple-choice " +
        "questions with exactly four options and exactly one correct answer. Never repeat a question. " +
        "Avoid 'all of the above' / 'none of the above'. Reply with JSON only.";

    public async Task<List<Question>> GenerateAsync(MockTestRequest r, CancellationToken ct = default)
    {
        int count = Math.Clamp(r.QuestionCount, 5, 40);
        int aptitude = (int)Math.Round(count * Math.Clamp(r.AptitudePercent, 0, 100) / 100.0);

        string prompt = $$"""
            Create a placement mock test for the company below.

            Company: {{r.CompanyName}}
            Role: {{r.JobRole ?? "Software / IT role"}}
            Tech stack: {{(string.IsNullOrWhiteSpace(r.TechStack) ? "not specified" : r.TechStack)}}
            Job description: {{Shorten(r.JobDescription, 2500)}}

            Requirements:
            - Exactly {{count}} questions: about {{aptitude}} aptitude/reasoning questions and {{count - aptitude}} technical questions matched to the tech stack and role.
            - Difficulty: {{r.Difficulty}}. Use "Easy", "Medium" or "Hard" for each question.
            - Technical questions may include short code snippets (use \n for line breaks).
            - Double-check every answer; for numeric questions, compute the answer before writing options.
            {{(string.IsNullOrWhiteSpace(r.ExtraInstructions) ? "" : "- Also: " + r.ExtraInstructions)}}

            Return JSON in exactly this shape:
            {"questions":[{"topic":"e.g. Quantitative Aptitude / Java / SQL","difficulty":"Easy|Medium|Hard",
              "question":"...","options":["...","...","...","..."],"answer":"A|B|C|D","explanation":"one or two sentences"}]}
            """;

        string reply = await _llm.CompleteJsonAsync(System, prompt, ct);
        var questions = Parse(reply, r.CompanyName);
        if (questions.Count == 0) throw new LlmException("The AI returned no usable questions. Try again.");
        return questions;
    }

    /// <summary>Converts the model's JSON into validated Question objects; invalid or duplicate items are dropped.</summary>
    public static List<Question> Parse(string reply, string companyName)
    {
        using var doc = JsonReply.Parse(reply);
        if (!doc.RootElement.TryGetProperty("questions", out var arr) || arr.ValueKind != JsonValueKind.Array)
            throw new LlmException("The AI reply has no 'questions' list.");

        var list = new List<Question>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in arr.EnumerateArray())
        {
            if (!item.TryGetProperty("options", out var opts) || opts.ValueKind != JsonValueKind.Array || opts.GetArrayLength() != 4)
                continue;
            var options = opts.EnumerateArray().Select(o => StripLetterPrefix(o.ToString().Trim())).ToArray();

            string answer = (item.GetString("answer") ?? "").Trim().ToUpperInvariant();
            if (answer.Length > 1) answer = answer.TrimStart('(').Substring(0, 1);        // "(B)" or "B) ..." -> "B"
            if (answer.Length == 1 && char.IsDigit(answer[0]))                              // 0-3 or 1-4
                answer = answer[0] switch { '0' => "A", '1' => "B", '2' => "C", '3' => "D", '4' => "D", _ => "" };

            var q = new Question
            {
                CompanyName = companyName,
                Topic = Trim(item.GetString("topic"), 100),
                Difficulty = Trim(item.GetString("difficulty"), 20),
                QuestionText = (item.GetString("question") ?? "").Trim(),
                OptionA = Trim(options[0], 500)!, OptionB = Trim(options[1], 500)!,
                OptionC = Trim(options[2], 500)!, OptionD = Trim(options[3], 500)!,
                CorrectOption = answer,
                Explanation = item.GetString("explanation")?.Trim()
            };
            if (q.Validate() != null) continue;
            if (!seen.Add(q.QuestionText)) continue;
            list.Add(q);
        }
        return list;
    }

    private static string StripLetterPrefix(string s) =>
        s.Length > 3 && "ABCDabcd".Contains(s[0]) && (s[1] == ')' || s[1] == '.' || s[1] == ':') ? s[2..].Trim()
        : s.Length > 4 && s[0] == '(' && "ABCDabcd".Contains(s[1]) && s[2] == ')' ? s[3..].Trim()
        : s;

    private static string? Trim(string? s, int max) => s == null ? null : s.Length > max ? s[..max] : s;

    internal static string Shorten(string? s, int max) =>
        string.IsNullOrWhiteSpace(s) ? "not provided" : s.Length > max ? s[..max] + "..." : s;
}

// ===================== 2. Plain-English questions -> read-only SQL =====================

public class SqlAnswer
{
    public string Sql { get; set; } = "";
    public string Explanation { get; set; } = "";
}

public class TextToSqlService
{
    private readonly ILlmClient _llm;
    public TextToSqlService(ILlmClient llm) => _llm = llm;

    // Meaning of values the schema alone doesn't explain
    private const string Hints = """
        Notes about the data:
        - Branch holds short codes such as CSE, IT, ECE, ME, CE, EE, CSE-AIML, CSE-DS.
        - CGPA is out of 10. TenthPercent and TwelfthPercent are 0-100.
        - Shortlist links students to the drives they are eligible for.
        - Allocations gives each shortlisted student one PC (PCs) in one time slot (TimeSlots) of a drive.
        - vw_AllocationDetails already joins allocations with student, company, lab, PC, date and time - prefer it for seating questions.
        - PCs.IsUnderMaintenance = 1 means the machine cannot be used.
        """;

    public async Task<SqlAnswer> GenerateAsync(string question, string schema, CancellationToken ct = default)
    {
        string system =
            "You translate questions from a college placement officer into ONE Microsoft SQL Server (T-SQL) SELECT query. " +
            "Rules: read-only SELECT (or WITH ... SELECT) only; a single statement; no comments; no semicolons; " +
            "use only the tables and columns listed; prefix tables with dbo.; use TOP 200 unless the user asks for a count or a specific number; " +
            "give columns readable aliases. If the question cannot be answered from these tables, return an empty sql. Reply with JSON only.";

        string prompt = $$"""
            Database tables (the only ones you may use):
            {{schema}}
            {{Hints}}
            Today's date is {{DateTime.Today:yyyy-MM-dd}}.

            Question: {{question}}

            Return: {"sql":"SELECT ...","explanation":"one short sentence describing what the query returns"}
            """;

        string reply = await _llm.CompleteJsonAsync(system, prompt, ct);
        using var doc = JsonReply.Parse(reply);
        var answer = new SqlAnswer
        {
            Sql = SqlGuard.Clean(doc.RootElement.GetString("sql") ?? ""),
            Explanation = doc.RootElement.GetString("explanation") ?? ""
        };
        if (answer.Sql.Length == 0)
            throw new LlmException(answer.Explanation.Length > 0 ? answer.Explanation : "The AI could not answer that from the placement data.");
        return answer;
    }

    /// <summary>Full pipeline: schema -> AI -> SqlGuard -> run as read-only user.</summary>
    public async Task<(SqlAnswer Answer, QueryResult Result)> AskAsync(string question, CancellationToken ct = default)
    {
        string schema = await Task.Run(ReadOnlyQueryRunner.DescribeVisibleSchema, ct);
        var answer = await GenerateAsync(question, schema, ct);
        if (!SqlGuard.IsSafeSelect(answer.Sql, out var reason))
            throw new LlmException("The generated query was blocked: " + reason + "\n\n" + answer.Sql);
        var result = await Task.Run(() => ReadOnlyQueryRunner.Run(answer.Sql), ct);
        return (answer, result);
    }
}

// ===================== 3. Email template drafting =====================

public class EmailTemplateGenerator
{
    private readonly ILlmClient _llm;
    public EmailTemplateGenerator(ILlmClient llm) => _llm = llm;

    /// <summary>
    /// Asks the AI for ONE template with placeholders. Only drive-level facts are sent
    /// (company, role, tech stack) - never any student's name, email or marks.
    /// </summary>
    public async Task<EmailTemplate> GenerateAsync(Drive drive, string tone, string? instructions, CancellationToken ct = default)
    {
        string system =
            "You write short, clear emails from a college Training & Placement Cell in India to students. " +
            "You must use the placeholders exactly as given (with curly braces) and never invent seat details. Reply with JSON only.";

        string prompt = $$"""
            Write an email template informing a shortlisted student of their placement test seat.

            Company: {{drive.CompanyName}}
            Role: {{drive.JobRole ?? "not specified"}}
            Tech stack (for a one-line preparation tip): {{drive.TechStack ?? "not specified"}}
            Tone: {{tone}}
            Extra instructions from the placement officer: {{(string.IsNullOrWhiteSpace(instructions) ? "none" : instructions)}}

            Available placeholders: {{string.Join(", ", EmailComposer.Placeholders)}}
            The body MUST contain {Lab}, {PC}, {Date}, {StartTime} and {EndTime}, and should end with {Signature}.
            Address the student as {FirstName}. Keep the body under 170 words. Use plain text (no markdown).

            Return: {"subject":"...","body":"..."}
            """;

        string reply = await _llm.CompleteJsonAsync(system, prompt, ct);
        using var doc = JsonReply.Parse(reply);
        var t = new EmailTemplate
        {
            Subject = (doc.RootElement.GetString("subject") ?? "").Trim(),
            Body = (doc.RootElement.GetString("body") ?? "").Replace("\r\n", "\n").Replace("\n", "\r\n").Trim()
        };
        if (t.Subject.Length == 0 || t.Body.Length == 0) throw new LlmException("The AI returned an empty email. Try again.");
        return t;
    }
}
