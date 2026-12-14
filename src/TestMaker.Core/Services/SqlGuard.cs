using System.Text;
using System.Text.RegularExpressions;

namespace TestMaker.Core.Services;

/// <summary>
/// First line of defence for AI-generated SQL: only a single, read-only SELECT is allowed.
///
/// This check is deliberately strict, but text checks alone can be fooled, so it is NOT the only
/// safeguard. Every query that passes is executed as the database user tm_ai_reader, which only
/// has SELECT permission on placement tables and cannot see dbo.Users (see ReadOnlyQueryRunner).
/// </summary>
public static partial class SqlGuard
{
    private static readonly string[] ForbiddenWords =
    {
        "INSERT", "UPDATE", "DELETE", "MERGE", "UPSERT", "DROP", "ALTER", "CREATE", "TRUNCATE",
        "EXEC", "EXECUTE", "GRANT", "REVOKE", "DENY", "INTO", "OPENROWSET", "OPENQUERY",
        "OPENDATASOURCE", "OPENXML", "BULK", "BACKUP", "RESTORE", "SHUTDOWN", "DBCC", "WAITFOR",
        "KILL", "RECONFIGURE", "USE", "DECLARE", "SET", "REVERT", "SETUSER", "GO", "TRAN",
        "TRANSACTION", "COMMIT", "ROLLBACK", "SAVE", "RAISERROR", "THROW", "PRINT", "CURSOR"
        // FETCH is allowed: "OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY" is valid read-only paging.
    };

    [GeneratedRegex(@"\b(xp|sp)_\w*", RegexOptions.IgnoreCase)]
    private static partial Regex SystemProcedure();

    [GeneratedRegex(@"\b(dbo\.)?\[?Users\]?\b", RegexOptions.IgnoreCase)]
    private static partial Regex UsersTable();

    [GeneratedRegex(@"^```(?:sql)?\s*|\s*```$", RegexOptions.IgnoreCase)]
    private static partial Regex CodeFence();

    /// <summary>Removes markdown fences and a trailing semicolon the model may add.</summary>
    public static string Clean(string sql)
    {
        string s = CodeFence().Replace(sql.Trim(), "").Trim();
        while (s.EndsWith(';')) s = s[..^1].TrimEnd();
        return s;
    }

    public static bool IsSafeSelect(string sql, out string reason)
    {
        string s = Clean(sql ?? "");
        if (s.Length == 0) { reason = "The query is empty."; return false; }
        if (s.Length > 4000) { reason = "The query is too long."; return false; }

        if (s.Contains("--") || s.Contains("/*") || s.Contains("*/"))
        {
            reason = "Comments are not allowed in generated queries.";
            return false;
        }

        // Blank out string literals and quoted identifiers so their contents are not
        // mistaken for keywords (e.g. WHERE Notes = 'update pending').
        string code;
        try { code = StripLiteralsAndIdentifiers(s); }
        catch (FormatException) { reason = "The query has an unclosed quote or bracket."; return false; }

        if (code.Contains(';')) { reason = "Only one statement is allowed."; return false; }

        string firstWord = Regex.Match(code.TrimStart('(', ' ', '\r', '\n', '\t'), @"^\w+").Value.ToUpperInvariant();
        if (firstWord != "SELECT" && firstWord != "WITH")
        {
            reason = "Only SELECT queries are allowed.";
            return false;
        }

        foreach (var word in ForbiddenWords)
        {
            if (Regex.IsMatch(code, $@"\b{word}\b", RegexOptions.IgnoreCase))
            {
                reason = $"The keyword {word} is not allowed (read-only queries only).";
                return false;
            }
        }

        if (SystemProcedure().IsMatch(code)) { reason = "System procedures are not allowed."; return false; }
        if (UsersTable().IsMatch(s)) { reason = "The Users table (admin accounts) is private."; return false; }

        reason = "OK";
        return true;
    }

    /// <summary>Replaces '...' literals and [..] / "..." identifiers with spaces. Throws FormatException if unclosed.</summary>
    private static string StripLiteralsAndIdentifiers(string s)
    {
        var sb = new StringBuilder(s.Length);
        int i = 0;
        while (i < s.Length)
        {
            char c = s[i];
            if (c == '\'' || c == '"' || c == '[')
            {
                char close = c == '[' ? ']' : c;
                int j = i + 1;
                while (true)
                {
                    if (j >= s.Length) throw new FormatException();
                    if (s[j] == close)
                    {
                        // '' inside a string (or ]] inside brackets) is an escaped quote
                        if (j + 1 < s.Length && s[j + 1] == close) { j += 2; continue; }
                        break;
                    }
                    j++;
                }
                sb.Append(' ', j - i + 1);
                i = j + 1;
            }
            else
            {
                sb.Append(c);
                i++;
            }
        }
        return sb.ToString();
    }
}
