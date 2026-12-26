namespace Shop.Domain.Customers;

/// <summary>Gespeicherte Adresse eines Kunden. Bestellungen kopieren sie später.</summary>
public sealed class Address
{
    public long Id { get; init; }
    public long UserId { get; init; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Company { get; set; }
    public required string Street { get; set; }
    public string? AddressLine2 { get; set; }
    public required string PostalCode { get; set; }
    public required string City { get; set; }
    public required string CountryCode { get; set; }
    public bool IsDefault { get; set; }
}
