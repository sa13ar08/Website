using Microsoft.EntityFrameworkCore;
using Shop.Application.Customers;
using Shop.Domain.Customers;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class ProfileRepository(ShopDbContext dbContext) : IProfileRepository
{
    public async Task<ProfileDto?> GetAsync(long userId, CancellationToken cancellationToken)
    {
        var data = await (
            from user in dbContext.Users
            join profile in dbContext.CustomerProfiles on user.Id equals profile.UserId
            where user.Id == userId
            select new { user.Email, profile.FirstName, profile.LastName, profile.Phone })
            .SingleOrDefaultAsync(cancellationToken);

        if (data is null)
        {
            return null;
        }

        var roles = await (
            from userRole in dbContext.UserRoles
            join role in dbContext.Roles on userRole.RoleId equals role.Id
            where userRole.UserId == userId
            orderby role.Name
            select role.Name!)
            .ToListAsync(cancellationToken);

        return new ProfileDto(data.Email!, data.FirstName, data.LastName, data.Phone, roles);
    }

    public Task<CustomerProfile?> FindAsync(long userId, CancellationToken cancellationToken) =>
        dbContext.CustomerProfiles.SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
