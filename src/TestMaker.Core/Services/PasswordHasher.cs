using System.Security.Cryptography;

namespace TestMaker.Core.Services;

/// <summary>
/// Salted PBKDF2-SHA256 password hashing. Stored format:
///   PBKDF2$iterations$base64(salt)$base64(hash)
/// The plain password is never stored or logged.
/// </summary>
public static class PasswordHasher
{
    private const int Iterations = 210_000;   // OWASP guidance for PBKDF2-HMAC-SHA256
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"PBKDF2${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('$');
        if (parts.Length != 4 || parts[0] != "PBKDF2" || !int.TryParse(parts[1], out int iterations))
            return false;

        byte[] salt, expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException) { return false; }

        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);   // constant-time compare
    }

    /// <summary>Returns an error message, or null if the password is acceptable.</summary>
    public static string? CheckStrength(string password)
    {
        if (password.Length < 8) return "Use at least 8 characters.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit)) return "Use both letters and numbers.";
        return null;
    }
}
