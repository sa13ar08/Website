using System.ComponentModel.DataAnnotations;

namespace Shop.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required(ErrorMessage = "Jwt:Key fehlt. Siehe README, Abschnitt JWT-Schlüssel.")]
    [MinLength(32, ErrorMessage = "Jwt:Key muss mindestens 32 Zeichen lang sein.")]
    public string Key { get; init; } = "";

    [Required]
    public string Issuer { get; init; } = "";

    [Required]
    public string Audience { get; init; } = "";

    [Range(1, 60)]
    public int AccessTokenMinutes { get; init; }

    [Range(1, 90)]
    public int RefreshTokenDays { get; init; }
}
