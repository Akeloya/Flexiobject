using System;
using System.Security.Cryptography;
using System.Text;

namespace FlexiObject.DbProvider.Security;

public static class PasswordStorage
{
    public const byte Pbkdf2Format = 1;
    private const int Iterations = 600000;

    public static string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"PBKDF2-SHA256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored, byte format)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;
        stored = stored.TrimEnd(' '); // Legacy SQL Server column is nchar(254).
        if (format == Pbkdf2Format)
        {
            var parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != "PBKDF2-SHA256" ||
                !int.TryParse(parts[1], out var iterations) || iterations < 10000 || iterations > 2000000) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                if (salt.Length != 16 || expected.Length != 32) return false;
                var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
                return CryptographicOperations.FixedTimeEquals(expected, actual);
            }
            catch (FormatException) { return false; }
        }
        if (format != 0) return false;
        // CoaSecurity.cs: the old implementation used this fixed AES key and IV,
        // then decoded the encrypted bytes as UTF-16 (including replacement characters).
        using var aes = Aes.Create();
        aes.Key = Convert.FromHexString("8E932979486C3AF91CB617952A1565AB7E9919C38DE12A8333E47D06E818D3EA");
        aes.IV = Convert.FromHexString("F985220918E6A26E730D6F96EE28A212");
        var encrypted = aes.EncryptCbc(Encoding.Unicode.GetBytes(password), aes.IV);
        var legacy = Encoding.Unicode.GetString(encrypted);
        return CryptographicOperations.FixedTimeEquals(Encoding.Unicode.GetBytes(stored), Encoding.Unicode.GetBytes(legacy));
    }
}
