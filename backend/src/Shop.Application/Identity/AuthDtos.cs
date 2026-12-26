using System.ComponentModel.DataAnnotations;

namespace Shop.Application.Identity;

public sealed record RegisterRequest(
    [Required(ErrorMessage = "Bitte E-Mail-Adresse angeben.")]
    [EmailAddress(ErrorMessage = "Die E-Mail-Adresse ist ungültig.")]
    [StringLength(256, ErrorMessage = "Die E-Mail-Adresse ist zu lang.")]
    string Email,

    [Required(ErrorMessage = "Bitte Passwort angeben.")]
    [StringLength(128, MinimumLength = 12, ErrorMessage = "Das Passwort muss 12 bis 128 Zeichen lang sein.")]
    string Password,

    [Required(ErrorMessage = "Bitte Vornamen angeben.")]
    [StringLength(100, ErrorMessage = "Der Vorname ist zu lang.")]
    string FirstName,

    [Required(ErrorMessage = "Bitte Nachnamen angeben.")]
    [StringLength(100, ErrorMessage = "Der Nachname ist zu lang.")]
    string LastName);

public sealed record LoginRequest(
    [Required(ErrorMessage = "Bitte E-Mail-Adresse angeben.")]
    [StringLength(256, ErrorMessage = "Die E-Mail-Adresse ist zu lang.")]
    string Email,

    [Required(ErrorMessage = "Bitte Passwort angeben.")]
    [StringLength(128, ErrorMessage = "Das Passwort ist zu lang.")]
    string Password);

public sealed record RefreshTokenRequest(
    [Required(ErrorMessage = "Das Refresh-Token fehlt.")]
    [StringLength(128, ErrorMessage = "Das Refresh-Token ist ungültig.")]
    string RefreshToken);

public sealed record ChangePasswordRequest(
    [Required(ErrorMessage = "Bitte das aktuelle Passwort angeben.")]
    [StringLength(128, ErrorMessage = "Das Passwort ist zu lang.")]
    string CurrentPassword,

    [Required(ErrorMessage = "Bitte das neue Passwort angeben.")]
    [StringLength(128, MinimumLength = 12, ErrorMessage = "Das Passwort muss 12 bis 128 Zeichen lang sein.")]
    string NewPassword);

public sealed record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
