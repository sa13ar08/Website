using Shop.Application.Common.Exceptions;

namespace Shop.Application.Customers;

public interface IProfileService
{
    Task<ProfileDto> GetAsync(long userId, CancellationToken cancellationToken);
}

public sealed class ProfileService(IProfileRepository repository) : IProfileService
{
    public async Task<ProfileDto> GetAsync(long userId, CancellationToken cancellationToken) =>
        await repository.GetAsync(userId, cancellationToken)
        ?? throw new NotFoundException("profile_not_found", "Das Profil wurde nicht gefunden.");
}
