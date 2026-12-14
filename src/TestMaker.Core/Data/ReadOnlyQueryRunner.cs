using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using TestMaker.Core.Services;

namespace TestMaker.Core.Data;

public class QueryResult
{
    public DataTable Table { get; set; } = new();
    public bool Truncated { get; set; }
}

/// <summary>
/// Runs AI-generated queries with least privilege (second safeguard after SqlGuard):
///   1. a dedicated, non-pooled connection is opened;
///   2. it switches to the database user tm_ai_reader with EXECUTE AS ... WITH NO REVERT,
///      so the query can never switch back to the admin's rights;
///   3. the connection is closed afterwards, discarding that security context.
/// tm_ai_reader can only SELECT placement tables and cannot read dbo.Users.
/// </summary>
public static class ReadOnlyQueryRunner
{
    public const string ReaderUser = "tm_ai_reader";
    public const int MaxRows = 1000;

    public static QueryResult Run(string sql)
    {
        if (!SqlGuard.IsSafeSelect(sql, out string reason))
            throw new InvalidOperationException("Query blocked: " + reason);

        using var conn = OpenAsReader();
        using var cmd = new SqlCommand(SqlGuard.Clean(sql), conn);
        cmd.CommandTimeout = 15;
        using var reader = cmd.ExecuteReader();

        // Copy at most MaxRows rows so a huge result can't freeze the UI
        var table = new DataTable();
        for (int i = 0; i < reader.FieldCount; i++)
        {
            string name = reader.GetName(i);
            if (string.IsNullOrWhiteSpace(name)) name = $"Column{i + 1}";
            while (table.Columns.Contains(name)) name += "_";
            table.Columns.Add(name, reader.GetFieldType(i));
        }

        var result = new QueryResult { Table = table };
        var values = new object[reader.FieldCount];
        while (reader.Read())
        {
            if (table.Rows.Count >= MaxRows) { result.Truncated = true; break; }
            reader.GetValues(values);
            table.Rows.Add(values);
        }
        return result;
    }

    /// <summary>
    /// Describes only the tables and columns that tm_ai_reader can see. This is all the AI receives
    /// for text-to-SQL - the table structure, never the student rows themselves.
    /// </summary>
    public static string DescribeVisibleSchema()
    {
        using var conn = OpenAsReader();
        using var cmd = new SqlCommand(
            @"SELECT c.TABLE_NAME, c.COLUMN_NAME, c.DATA_TYPE, t.TABLE_TYPE
              FROM INFORMATION_SCHEMA.COLUMNS c
              JOIN INFORMATION_SCHEMA.TABLES t ON t.TABLE_SCHEMA = c.TABLE_SCHEMA AND t.TABLE_NAME = c.TABLE_NAME
              WHERE c.TABLE_SCHEMA = 'dbo' AND HAS_PERMS_BY_NAME('dbo.' + QUOTENAME(c.TABLE_NAME), 'OBJECT', 'SELECT') = 1
              ORDER BY c.TABLE_NAME, c.ORDINAL_POSITION", conn);
        using var r = cmd.ExecuteReader();

        var sb = new StringBuilder();
        string? current = null;
        while (r.Read())
        {
            string table = r.GetString(0);
            if (table != current)
            {
                if (current != null) sb.AppendLine(")");
                sb.Append($"dbo.{table}{(r.GetString(3) == "VIEW" ? " [view]" : "")} (");
                current = table;
            }
            else sb.Append(", ");
            sb.Append($"{r.GetString(1)} {r.GetString(2)}");
        }
        if (current != null) sb.AppendLine(")");
        return sb.ToString();
    }

    private static SqlConnection OpenAsReader()
    {
        var conn = new SqlConnection(Db.Settings.BuildConnectionString(pooling: false));
        conn.Open();
        try
        {
            using var impersonate = new SqlCommand($"EXECUTE AS USER = '{ReaderUser}' WITH NO REVERT;", conn);
            impersonate.ExecuteNonQuery();
            return conn;
        }
        catch (SqlException ex)
        {
            conn.Dispose();
            throw new InvalidOperationException(
                "Could not switch to the read-only database user. Open Settings and click 'Create / update database' " +
                "to (re)create it. SQL Server said: " + ex.Message, ex);
        }
    }
}
