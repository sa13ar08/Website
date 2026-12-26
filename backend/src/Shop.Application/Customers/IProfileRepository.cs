namespace Shop.Application.Customers;

public interface IProfileRepository
{
    Task<ProfileDto?> GetAsync(long userId, CancellationToken cancellationToken);
}
