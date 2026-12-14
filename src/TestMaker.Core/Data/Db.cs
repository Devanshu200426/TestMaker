using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using TestMaker.Core.Config;

namespace TestMaker.Core.Data;

/// <summary>
/// Central place for opening connections (ADO.NET) plus small helpers used by every repository.
/// All SQL in this project uses parameters (@name) - never string concatenation of user input.
/// </summary>
public static class Db
{
    public static AppSettings Settings { get; set; } = new();

    public static SqlConnection Open()
    {
        var conn = new SqlConnection(Settings.BuildConnectionString());
        conn.Open();
        return conn;
    }

    public static SqlCommand Command(SqlConnection conn, string sql, SqlTransaction? tx = null)
    {
        var cmd = new SqlCommand(sql, conn, tx);
        cmd.CommandTimeout = 30;
        return cmd;
    }

    /// <summary>Adds a parameter, turning C# null into SQL NULL.</summary>
    public static SqlCommand With(this SqlCommand cmd, string name, object? value)
    {
        cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static DataTable Query(string sql, params (string Name, object? Value)[] args)
    {
        using var conn = Open();
        using var cmd = Command(conn, sql);
        foreach (var (n, v) in args) cmd.With(n, v);
        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    public static int Execute(string sql, params (string Name, object? Value)[] args)
    {
        using var conn = Open();
        using var cmd = Command(conn, sql);
        foreach (var (n, v) in args) cmd.With(n, v);
        return cmd.ExecuteNonQuery();
    }

    public static T? Scalar<T>(string sql, params (string Name, object? Value)[] args)
    {
        using var conn = Open();
        using var cmd = Command(conn, sql);
        foreach (var (n, v) in args) cmd.With(n, v);
        object? result = cmd.ExecuteScalar();
        if (result == null || result == DBNull.Value) return default;
        return (T)Convert.ChangeType(result, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }

    // ---- reader helpers (nullable-aware) ----
    public static string Str(this IDataRecord r, string col) =>
        r[col] is DBNull ? "" : Convert.ToString(r[col]) ?? "";
    public static string? StrOrNull(this IDataRecord r, string col) =>
        r[col] is DBNull ? null : Convert.ToString(r[col]);
    public static int Int(this IDataRecord r, string col) => Convert.ToInt32(r[col]);
    public static int? IntOrNull(this IDataRecord r, string col) => r[col] is DBNull ? null : Convert.ToInt32(r[col]);
    public static decimal? DecOrNull(this IDataRecord r, string col) => r[col] is DBNull ? null : Convert.ToDecimal(r[col]);
    public static bool Bool(this IDataRecord r, string col) => Convert.ToBoolean(r[col]);
    public static DateTime? DateOrNull(this IDataRecord r, string col) => r[col] is DBNull ? null : Convert.ToDateTime(r[col]);
    public static TimeSpan Time(this IDataRecord r, string col) => (TimeSpan)r[col];

    /// <summary>Friendly message for the most common SQL Server errors.</summary>
    public static string Explain(Exception ex) => ex switch
    {
        SqlException sql when sql.Number is -1 or 2 or 53 or 26 =>
            $"Cannot reach SQL Server '{Settings.SqlServer}'. Check that the SQL Server service is running and the server name in Settings is correct.",
        SqlException sql when sql.Number == 4060 =>
            $"The database '{Settings.DatabaseName}' does not exist yet. Open Settings and click 'Create / update database'.",
        SqlException sql when sql.Number == 18456 =>
            "SQL Server rejected the login. Check Windows/SQL authentication in Settings.",
        SqlException sql when sql.Number is 2627 or 2601 =>
            "That record already exists (duplicate value).",
        SqlException sql when sql.Number == 547 =>
            "This record is still used elsewhere (for example in allocations), so it cannot be changed or deleted.",
        SqlException sql => $"Database error {sql.Number}: {sql.Message}",
        _ => ex.Message
    };
}

/// <summary>Creates the database on first run and applies the schema script (safe to re-run).</summary>
public static class DatabaseInstaller
{
    public static string SchemaScript()
    {
        var asm = Assembly.GetExecutingAssembly();
        using var stream = asm.GetManifestResourceStream("TestMaker.Core.Schema.sql")
            ?? throw new InvalidOperationException("Schema script is missing from the build.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    /// <summary>Splits a script into batches on lines that contain only GO (like SSMS does).</summary>
    public static List<string> SplitBatches(string script) =>
        Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
             .Select(b => b.Trim())
             .Where(b => b.Length > 0 && !IsOnlyComments(b))
             .ToList();

    private static bool IsOnlyComments(string batch) =>
        Regex.Replace(Regex.Replace(batch, @"/\*.*?\*/", "", RegexOptions.Singleline), @"--.*$", "", RegexOptions.Multiline).Trim().Length == 0;

    /// <summary>Returns true if the database had to be created.</summary>
    public static bool EnsureDatabase(AppSettings settings)
    {
        bool created = false;
        string dbName = settings.DatabaseName.Trim();
        if (!Regex.IsMatch(dbName, @"^[A-Za-z_][A-Za-z0-9_]{0,99}$"))
            throw new ArgumentException("Database name may contain only letters, digits and underscores.");

        using (var master = new SqlConnection(settings.BuildConnectionString(master: true, pooling: false)))
        {
            master.Open();
            using var check = new SqlCommand("SELECT DB_ID(@name)", master);
            check.Parameters.AddWithValue("@name", dbName);
            if (check.ExecuteScalar() is DBNull or null)
            {
                // Name is validated above; CREATE DATABASE cannot take a parameter
                using var create = new SqlCommand($"CREATE DATABASE [{dbName}]", master);
                create.CommandTimeout = 120;
                create.ExecuteNonQuery();
                created = true;
            }
        }

        using var conn = new SqlConnection(settings.BuildConnectionString(pooling: false));
        conn.Open();
        foreach (var batch in SplitBatches(SchemaScript()))
        {
            using var cmd = new SqlCommand(batch, conn);
            cmd.CommandTimeout = 60;
            cmd.ExecuteNonQuery();
        }
        return created;
    }

    /// <summary>Quick connectivity test used by the Settings screen.</summary>
    public static string TestConnection(AppSettings settings)
    {
        using var conn = new SqlConnection(settings.BuildConnectionString(master: true, pooling: false));
        conn.Open();
        using var cmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(50)) + ' ' + CAST(SERVERPROPERTY('Edition') AS nvarchar(100)), DB_ID(@db)", conn);
        cmd.Parameters.AddWithValue("@db", settings.DatabaseName.Trim());
        using var r = cmd.ExecuteReader();
        r.Read();
        string version = r.GetString(0);
        bool dbExists = !r.IsDBNull(1);
        return $"Connected to SQL Server {version}. Database '{settings.DatabaseName}' " +
               (dbExists ? "exists." : "does not exist yet - click 'Create / update database'.");
    }
}
