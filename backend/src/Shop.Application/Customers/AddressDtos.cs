using System.ComponentModel.DataAnnotations;

namespace Shop.Application.Customers;

public sealed record AddressDto(
    long Id,
    string FirstName,
    string LastName,
    string? Company,
    string Street,
    string? AddressLine2,
    string PostalCode,
    string City,
    string CountryCode,
    bool IsDefault);

/// <summary>Gilt für das Anlegen und das Ändern einer Adresse.</summary>
public sealed record SaveAddressRequest(
    [Required(ErrorMessage = "Bitte Vornamen angeben.")]
    [StringLength(100, ErrorMessage = "Der Vorname ist zu lang.")]
    string FirstName,

    [Required(ErrorMessage = "Bitte Nachnamen angeben.")]
    [StringLength(100, ErrorMessage = "Der Nachname ist zu lang.")]
    string LastName,

    [StringLength(150, ErrorMessage = "Der Firmenname ist zu lang.")]
    string? Company,

    [Required(ErrorMessage = "Bitte Straße und Hausnummer angeben.")]
    [StringLength(150, ErrorMessage = "Die Straße ist zu lang.")]
    string Street,

    [StringLength(150, ErrorMessage = "Der Adresszusatz ist zu lang.")]
    string? AddressLine2,

    [Required(ErrorMessage = "Bitte Postleitzahl angeben.")]
    [StringLength(10, ErrorMessage = "Die Postleitzahl ist zu lang.")]
    string PostalCode,

    [Required(ErrorMessage = "Bitte Ort angeben.")]
    [StringLength(100, ErrorMessage = "Der Ort ist zu lang.")]
    string City,

    [Required(ErrorMessage = "Bitte Land angeben.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "Das Land muss als zweistelliger Code angegeben werden, z. B. AT.")]
    string CountryCode,

    bool IsDefault);
