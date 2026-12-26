using Shop.Application.Common;
using Shop.Application.Common.Exceptions;
using Shop.Domain.Customers;

namespace Shop.Application.Customers;

public interface IAddressService
{
    Task<IReadOnlyList<AddressDto>> ListAsync(long userId, CancellationToken cancellationToken);
    Task<AddressDto> CreateAsync(long userId, SaveAddressRequest request, CancellationToken cancellationToken);
    Task<AddressDto> UpdateAsync(long userId, long addressId, SaveAddressRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(long userId, long addressId, CancellationToken cancellationToken);
}

public sealed class AddressService(IAddressRepository repository) : IAddressService
{
    private const int MaxAddresses = 20;

    public async Task<IReadOnlyList<AddressDto>> ListAsync(long userId, CancellationToken cancellationToken) =>
        (await repository.ListAsync(userId, cancellationToken)).Select(ToDto).ToList();

    public async Task<AddressDto> CreateAsync(
        long userId, SaveAddressRequest request, CancellationToken cancellationToken)
    {
        var (countryCode, postalCode) = ValidateDestination(request);
        var existing = await repository.ListAsync(userId, cancellationToken);

        if (existing.Count >= MaxAddresses)
        {
            throw new BusinessRuleException(
                "address_limit_reached", $"Es sind höchstens {MaxAddresses} Adressen möglich.");
        }

        var address = new Address
        {
            UserId = userId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Company = request.Company.TrimToNull(),
            Street = request.Street.Trim(),
            AddressLine2 = request.AddressLine2.TrimToNull(),
            PostalCode = postalCode,
            City = request.City.Trim(),
            CountryCode = countryCode,
            // Die erste Adresse ist immer die Standardadresse.
            IsDefault = request.IsDefault || existing.Count == 0
        };

        await repository.SaveAsync(address, cancellationToken);

        return ToDto(address);
    }

    public async Task<AddressDto> UpdateAsync(
        long userId, long addressId, SaveAddressRequest request, CancellationToken cancellationToken)
    {
        var (countryCode, postalCode) = ValidateDestination(request);
        var address = await FindAsync(userId, addressId, cancellationToken);

        address.FirstName = request.FirstName.Trim();
        address.LastName = request.LastName.Trim();
        address.Company = request.Company.TrimToNull();
        address.Street = request.Street.Trim();
        address.AddressLine2 = request.AddressLine2.TrimToNull();
        address.PostalCode = postalCode;
        address.City = request.City.Trim();
        address.CountryCode = countryCode;
        // Abwählen geht nicht direkt: Dafür wird eine andere Adresse zur Standardadresse.
        address.IsDefault = address.IsDefault || request.IsDefault;

        await repository.SaveAsync(address, cancellationToken);

        return ToDto(address);
    }

    public async Task DeleteAsync(long userId, long addressId, CancellationToken cancellationToken) =>
        await repository.DeleteAsync(await FindAsync(userId, addressId, cancellationToken), cancellationToken);

    // Sucht immer mit der Benutzer-ID. Eine fremde Adresse ist damit "nicht gefunden".
    private async Task<Address> FindAsync(long userId, long addressId, CancellationToken cancellationToken) =>
        await repository.FindAsync(userId, addressId, cancellationToken)
        ?? throw new NotFoundException("address_not_found", "Die Adresse wurde nicht gefunden.");

    private static (string CountryCode, string PostalCode) ValidateDestination(SaveAddressRequest request)
    {
        var countryCode = request.CountryCode.ToUpperInvariant();
        var postalCode = request.PostalCode.Trim();

        if (!DeliveryCountries.IsSupported(countryCode))
        {
            throw new BusinessRuleException(
                "country_not_supported", "Wir liefern derzeit nur nach Österreich und Deutschland.");
        }

        if (!DeliveryCountries.IsValidPostalCode(countryCode, postalCode))
        {
            throw new BusinessRuleException(
                "postal_code_invalid", "Die Postleitzahl passt nicht zum ausgewählten Land.");
        }

        return (countryCode, postalCode);
    }

    private static AddressDto ToDto(Address address) => new(
        address.Id, address.FirstName, address.LastName, address.Company, address.Street,
        address.AddressLine2, address.PostalCode, address.City, address.CountryCode, address.IsDefault);
}
