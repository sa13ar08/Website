using Shop.Application.Common;
using Shop.Application.Common.Exceptions;

namespace Shop.Application.Customers;

public interface IProfileService
{
    Task<ProfileDto> GetAsync(long userId, CancellationToken cancellationToken);
    Task<ProfileDto> UpdateAsync(long userId, UpdateProfileRequest request, CancellationToken cancellationToken);
}

public sealed class ProfileService(IProfileRepository repository) : IProfileService
{
    public async Task<ProfileDto> GetAsync(long userId, CancellationToken cancellationToken) =>
        await repository.GetAsync(userId, cancellationToken) ?? throw NotFound();

    public async Task<ProfileDto> UpdateAsync(
        long userId, UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await repository.FindAsync(userId, cancellationToken) ?? throw NotFound();

        profile.FirstName = request.FirstName.Trim();
        profile.LastName = request.LastName.Trim();
        profile.Phone = request.Phone.TrimToNull();

        await repository.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, cancellationToken);
    }

    private static NotFoundException NotFound() =>
        new("profile_not_found", "Das Profil wurde nicht gefunden.");
}
