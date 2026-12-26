using System.ComponentModel.DataAnnotations;

namespace Shop.Application.Customers;

public sealed record ProfileDto(
    string Email,
    string FirstName,
    string LastName,
    string? Phone,
    IReadOnlyList<string> Roles);

public sealed record UpdateProfileRequest(
    [Required(ErrorMessage = "Bitte Vornamen angeben.")]
    [StringLength(100, ErrorMessage = "Der Vorname ist zu lang.")]
    string FirstName,

    [Required(ErrorMessage = "Bitte Nachnamen angeben.")]
    [StringLength(100, ErrorMessage = "Der Nachname ist zu lang.")]
    string LastName,

    [RegularExpression(@"^\+?[0-9 ()/\-]{5,29}$", ErrorMessage = "Die Telefonnummer ist ungültig.")]
    string? Phone);
