using Shop.Domain.Customers;

namespace Shop.Application.Customers;

public interface IAddressRepository
{
    /// <summary>Alle Adressen des Kunden, die Standardadresse zuerst.</summary>
    Task<List<Address>> ListAsync(long userId, CancellationToken cancellationToken);

    Task<Address?> FindAsync(long userId, long addressId, CancellationToken cancellationToken);

    /// <summary>Speichert die Adresse. Ist sie Standard, verlieren alle anderen diese Markierung.</summary>
    Task SaveAsync(Address address, CancellationToken cancellationToken);

    /// <summary>Löscht die Adresse. War sie Standard, rückt die zuletzt angelegte nach.</summary>
    Task DeleteAsync(Address address, CancellationToken cancellationToken);
}
