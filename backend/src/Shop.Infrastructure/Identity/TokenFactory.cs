using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Shop.Infrastructure.Identity;

/// <summary>Erzeugt Access-Tokens (JWT) und zufällige Refresh-Tokens.</summary>
public sealed class TokenFactory(IOptions<JwtOptions> options)
{
    public const string RoleClaim = "role";

    private readonly JwtOptions _options = options.Value;

    public static SymmetricSecurityKey CreateKey(string key) => new(Encoding.UTF8.GetBytes(key));

    public (string Token, DateTime ExpiresAt) CreateAccessToken(
        ApplicationUser user, IList<string> roles, DateTime now)
    {
        var expiresAt = now.AddMinutes(_options.AccessTokenMinutes);

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expiresAt,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = user.Id.ToString(),
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString(),
                [RoleClaim] = roles.ToArray()
            },
            SigningCredentials = new SigningCredentials(
                CreateKey(_options.Key), SecurityAlgorithms.HmacSha256)
        });

        return (token, expiresAt);
    }

    public (string Token, DateTime ExpiresAt) CreateRefreshToken(DateTime now) =>
        (Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), now.AddDays(_options.RefreshTokenDays));

    public static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
