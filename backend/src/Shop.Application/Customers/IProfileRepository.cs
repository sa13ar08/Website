using Shop.Domain.Customers;

namespace Shop.Application.Customers;

public interface IProfileRepository
{
    Task<ProfileDto?> GetAsync(long userId, CancellationToken cancellationToken);
    Task<CustomerProfile?> FindAsync(long userId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
