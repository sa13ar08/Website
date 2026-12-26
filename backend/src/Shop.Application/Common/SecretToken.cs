using System.Security.Cryptography;
using System.Text;

namespace Shop.Application.Common;

/// <summary>Zufällige Geheimnisse, von denen nur der Hash gespeichert wird.</summary>
public static class SecretToken
{
    private const int ByteCount = 32;

    public static string Create() => Convert.ToHexString(RandomNumberGenerator.GetBytes(ByteCount));

    public static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    /// <summary>Prüft nur die Form. Selbst ausgedachte, leicht zu erratende Tokens fallen so durch.</summary>
    public static bool IsWellFormed(string? token) =>
        token?.Length == ByteCount * 2 && token.All(char.IsAsciiHexDigitUpper);
}
