using System.ComponentModel.DataAnnotations;
using Shop.Application.Common;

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

    [RegularExpression(ValidationPatterns.Phone, ErrorMessage = "Die Telefonnummer ist ungültig.")]
    string? Phone);
