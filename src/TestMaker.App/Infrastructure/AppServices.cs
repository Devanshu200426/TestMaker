using System.Runtime.InteropServices;
using System.Text;
using TestMaker.Core.AI;
using TestMaker.Core.Config;
using TestMaker.Core.Data;

namespace TestMaker.App;

/// <summary>App-wide services: settings (with encrypted secrets) and the AI client.</summary>
internal static class AppServices
{
    public static SettingsStore Store { get; } = new(Dpapi.Protect, Dpapi.Unprotect);
    public static AppSettings Settings { get; private set; } = new();
    public static string CurrentUser { get; set; } = "";

    public static void LoadSettings()
    {
        Settings = Store.Load();
        Db.Settings = Settings;
    }

    public static void SaveSettings(AppSettings settings)
    {
        Store.Save(settings);
        Settings = settings;
        Db.Settings = settings;
    }

    /// <summary>Creates the client for the provider chosen in Settings (throws LlmException if no key).</summary>
    public static ILlmClient CreateLlm() => LlmClientFactory.Create(Settings);
}

/// <summary>
/// Windows DPAPI (CryptProtectData): encrypts secrets so only the same Windows user on the
/// same PC can decrypt them. Used for API keys and the SQL password in settings.json.
/// </summary>
internal static class Dpapi
{
    [StructLayout(LayoutKind.Sequential)]
    private struct DataBlob
    {
        public int cbData;
        public IntPtr pbData;
    }

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptProtectData(ref DataBlob pDataIn, string? szDataDescr, IntPtr pOptionalEntropy,
        IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, ref DataBlob pDataOut);

    [DllImport("crypt32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool CryptUnprotectData(ref DataBlob pDataIn, IntPtr ppszDataDescr, IntPtr pOptionalEntropy,
        IntPtr pvReserved, IntPtr pPromptStruct, int dwFlags, ref DataBlob pDataOut);

    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr hMem);

    private const int UiForbidden = 0x1;
    private const string Prefix = "dpapi:";

    public static string Protect(string plain)
    {
        byte[] output = Transform(Encoding.UTF8.GetBytes(plain), protect: true);
        return Prefix + Convert.ToBase64String(output);
    }

    public static string Unprotect(string stored)
    {
        if (!stored.StartsWith(Prefix, StringComparison.Ordinal)) return stored;   // plain text typed into the file by hand
        byte[] output = Transform(Convert.FromBase64String(stored[Prefix.Length..]), protect: false);
        return Encoding.UTF8.GetString(output);
    }

    private static byte[] Transform(byte[] input, bool protect)
    {
        var inBlob = new DataBlob { cbData = input.Length, pbData = Marshal.AllocHGlobal(input.Length) };
        var outBlob = new DataBlob();
        try
        {
            Marshal.Copy(input, 0, inBlob.pbData, input.Length);
            bool ok = protect
                ? CryptProtectData(ref inBlob, "TestMaker", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, UiForbidden, ref outBlob)
                : CryptUnprotectData(ref inBlob, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, UiForbidden, ref outBlob);
            if (!ok) throw new InvalidOperationException("Windows could not " + (protect ? "encrypt" : "decrypt") + " the secret.");

            var result = new byte[outBlob.cbData];
            Marshal.Copy(outBlob.pbData, result, 0, outBlob.cbData);
            return result;
        }
        finally
        {
            Marshal.FreeHGlobal(inBlob.pbData);
            if (outBlob.pbData != IntPtr.Zero) LocalFree(outBlob.pbData);
        }
    }
}
