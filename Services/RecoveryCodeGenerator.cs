using System.Security.Cryptography;
using System.Text;

namespace Discussions.Services;

public static class RecoveryCodeGenerator
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static IReadOnlyList<string> Generate(int count = 10)
    {
        return Enumerable.Range(0, count).Select(_ => GenerateOne()).ToList();
    }

    public static string Hash(string code)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Normalize(code))));
    }

    public static string Normalize(string code)
    {
        return code.Trim().Replace("-", "").ToUpperInvariant();
    }

    private static string GenerateOne()
    {
        var chars = new char[10];

        for (var i = 0; i < chars.Length; i++)
        {
            chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        }

        return $"{new string(chars, 0, 5)}-{new string(chars, 5, 5)}";
    }
}
