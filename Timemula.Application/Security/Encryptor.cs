using System.Security.Cryptography;
using System.Text;

namespace Timemula.Application.Security;

public enum PasswordVerificationResult
{
    Failed = 0,
    Success = 1,
    SuccessRehashNeeded = 2
}

public static class Encryptor
{
    private const string PasswordHashPrefix = "$p$";
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int IterationCount = 100_000;

    [Obsolete("Legacy MD5 compatibility only.")]
    public static string Md5Hash(string text)
    {
        MD5 md5 = new MD5CryptoServiceProvider();
        md5.ComputeHash(Encoding.ASCII.GetBytes(text));

        var result = md5.Hash;

        var strBuilder = new StringBuilder();
        for (var i = 0; i < result!.Length; i++)
        {
            strBuilder.Append(result[i].ToString("x2"));
        }

        return strBuilder.ToString();
    }

    public static string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, IterationCount, HashAlgorithmName.SHA256, KeySize);

        var payload = new byte[SaltSize + KeySize];
        Buffer.BlockCopy(salt, 0, payload, 0, SaltSize);
        Buffer.BlockCopy(key, 0, payload, SaltSize, KeySize);

        return PasswordHashPrefix + Convert.ToBase64String(payload);
    }

    public static PasswordVerificationResult VerifyPassword(string password, string storedPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedPasswordHash))
        {
            return PasswordVerificationResult.Failed;
        }

        if (storedPasswordHash.StartsWith(PasswordHashPrefix, StringComparison.Ordinal))
        {
            return VerifyPbkdf2Password(password, storedPasswordHash)
                ? PasswordVerificationResult.Success
                : PasswordVerificationResult.Failed;
        }

        if (IsLegacyMd5Hash(storedPasswordHash))
        {
            var legacyHash = Md5Hash(password);
            var isMatch = CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(legacyHash),
                Encoding.ASCII.GetBytes(storedPasswordHash));

            return isMatch
                ? PasswordVerificationResult.SuccessRehashNeeded
                : PasswordVerificationResult.Failed;
        }

        return PasswordVerificationResult.Failed;
    }

    public static string RandomString(int length)
    {
        var random = new Random();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    private static bool VerifyPbkdf2Password(string password, string storedPasswordHash)
    {
        try
        {
            var encodedPayload = storedPasswordHash[PasswordHashPrefix.Length..];
            var payload = Convert.FromBase64String(encodedPayload);

            if (payload.Length != SaltSize + KeySize)
            {
                return false;
            }

            var salt = payload[..SaltSize];
            var expectedKey = payload[SaltSize..];
            var actualKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, IterationCount, HashAlgorithmName.SHA256, KeySize);

            return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static bool IsLegacyMd5Hash(string storedPasswordHash) =>
        storedPasswordHash.Length == 32 &&
        storedPasswordHash.All(Uri.IsHexDigit);
}
