namespace Shop.Application.Customers;

public sealed record ProfileDto(
    string Email,
    string FirstName,
    string LastName,
    string? Phone,
    IReadOnlyList<string> Roles);
