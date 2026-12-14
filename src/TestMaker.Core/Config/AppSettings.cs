using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace TestMaker.Core.Config;

/// <summary>User settings, saved as JSON in %AppData%\TestMaker\settings.json.</summary>
public class AppSettings
{
    // ---- Database ----
    public string SqlServer { get; set; } = @".\SQLEXPRESS";
    public string DatabaseName { get; set; } = "TestMakerDB";
    public bool UseWindowsAuth { get; set; } = true;
    public string SqlUser { get; set; } = "";
    public string SqlPassword { get; set; } = "";     // stored encrypted (see SettingsStore)

    // ---- AI ----
    public string AiProvider { get; set; } = "Gemini";  // "Gemini" or "OpenAI"
    public string GeminiApiKey { get; set; } = "";      // stored encrypted
    public string GeminiModel { get; set; } = "gemini-3.5-flash-lite";
    public string OpenAiApiKey { get; set; } = "";      // stored encrypted
    public string OpenAiModel { get; set; } = "gpt-4.1-mini";

    // ---- Institute ----
    public string InstituteName { get; set; } = "";
    public string EmailSignature { get; set; } = "Training & Placement Cell";

    /// <summary>Connection string for the Test Maker database (or master, when creating it).</summary>
    public string BuildConnectionString(bool master = false, bool pooling = true)
    {
        var b = new SqlConnectionStringBuilder
        {
            DataSource = SqlServer.Trim(),
            InitialCatalog = master ? "master" : DatabaseName.Trim(),
            IntegratedSecurity = UseWindowsAuth,
            TrustServerCertificate = true,   // local SQL Server Express uses a self-signed certificate
            ConnectTimeout = 8,
            ApplicationName = "TestMaker",
            Pooling = pooling
        };
        if (!UseWindowsAuth)
        {
            b.UserID = SqlUser;
            b.Password = SqlPassword;
        }
        return b.ConnectionString;
    }

    /// <summary>The API key for the selected provider; falls back to GEMINI_API_KEY / OPENAI_API_KEY environment variables.</summary>
    public string ActiveApiKey =>
        IsOpenAi
            ? (OpenAiApiKey.Length > 0 ? OpenAiApiKey : Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "")
            : (GeminiApiKey.Length > 0 ? GeminiApiKey : Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "");

    public bool IsOpenAi => AiProvider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase);

    public AppSettings Clone() => (AppSettings)MemberwiseClone();
}

/// <summary>
/// Loads/saves settings. Secrets (API keys, SQL password) are passed through the
/// protect/unprotect functions supplied by the app - on Windows that is DPAPI, which
/// encrypts them so only the same Windows user on the same PC can read them.
/// </summary>
public class SettingsStore
{
    private readonly string _path;
    private readonly Func<string, string> _protect;
    private readonly Func<string, string> _unprotect;
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public SettingsStore(Func<string, string> protect, Func<string, string> unprotect, string? path = null)
    {
        _protect = protect;
        _unprotect = unprotect;
        _path = path ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TestMaker", "settings.json");
    }

    public string FilePath => _path;

    public AppSettings Load()
    {
        if (!File.Exists(_path)) return new AppSettings();
        try
        {
            var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_path)) ?? new AppSettings();
            s.GeminiApiKey = SafeUnprotect(s.GeminiApiKey);
            s.OpenAiApiKey = SafeUnprotect(s.OpenAiApiKey);
            s.SqlPassword = SafeUnprotect(s.SqlPassword);
            return s;
        }
        catch (JsonException)
        {
            return new AppSettings();   // corrupted file: start fresh rather than crash
        }
    }

    public void Save(AppSettings settings)
    {
        var copy = settings.Clone();
        copy.GeminiApiKey = copy.GeminiApiKey.Length > 0 ? _protect(copy.GeminiApiKey) : "";
        copy.OpenAiApiKey = copy.OpenAiApiKey.Length > 0 ? _protect(copy.OpenAiApiKey) : "";
        copy.SqlPassword = copy.SqlPassword.Length > 0 ? _protect(copy.SqlPassword) : "";
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonSerializer.Serialize(copy, Json));
    }

    private string SafeUnprotect(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        try { return _unprotect(value); }
        catch { return ""; }   // copied from another PC/user: secret can't be decrypted, ask again
    }
}
