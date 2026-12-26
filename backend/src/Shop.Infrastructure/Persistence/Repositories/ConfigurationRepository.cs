using Microsoft.EntityFrameworkCore;
using Shop.Application.Configurator;
using Shop.Domain.Configurator;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class ConfigurationRepository(ShopDbContext dbContext) : IConfigurationRepository
{
    public Task<Configuration?> FindAsync(
        Guid publicId, ConfigurationOwner owner, CancellationToken cancellationToken) =>
        OwnedBy(owner)
            .AsSplitQuery()
            .Include(c => c.Product)
            .Include(c => c.Fabric)
            .Include(c => c.Selections).ThenInclude(s => s.Group)
            .Include(c => c.Selections).ThenInclude(s => s.Value)
            .Include(c => c.Measurements).ThenInclude(m => m.Definition)
            .Where(c => c.PublicId == publicId)
            .SingleOrDefaultAsync(cancellationToken);

    public Task<List<ConfigurationSummaryDto>> ListAsync(
        ConfigurationOwner owner, CancellationToken cancellationToken) =>
        OwnedBy(owner)
            .OrderByDescending(c => c.UpdatedAt)
            .Select(c => new ConfigurationSummaryDto(
                c.PublicId,
                c.Product.Slug,
                c.Product.Name,
                c.Fabric == null ? null : c.Fabric.Name,
                c.EstimatedPrice,
                c.UpdatedAt))
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(ConfigurationOwner owner, CancellationToken cancellationToken) =>
        OwnedBy(owner).CountAsync(cancellationToken);

    public Task<long> GetProductIdAsync(string slug, CancellationToken cancellationToken) =>
        dbContext.Products.Where(p => p.Slug == slug).Select(p => p.Id).SingleAsync(cancellationToken);

    public Task<long> GetFabricIdAsync(string code, CancellationToken cancellationToken) =>
        dbContext.Fabrics.Where(f => f.Code == code).Select(f => f.Id).SingleAsync(cancellationToken);

    public async Task SaveAsync(Configuration configuration, CancellationToken cancellationToken)
    {
        if (configuration.Id == 0)
        {
            dbContext.Configurations.Add(configuration);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Configuration configuration, CancellationToken cancellationToken)
    {
        dbContext.Configurations.Remove(configuration);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task ClaimAsync(string guestTokenHash, long userId, CancellationToken cancellationToken) =>
        dbContext.Configurations
            .Where(c => c.GuestTokenHash == guestTokenHash)
            .ExecuteUpdateAsync(
                update => update
                    .SetProperty(c => c.UserId, userId)
                    .SetProperty(c => c.GuestTokenHash, (string?)null),
                cancellationToken);

    public Task DeleteGuestDraftsAsync(DateTime unchangedSince, CancellationToken cancellationToken) =>
        dbContext.Configurations
            .Where(c => c.UserId == null && c.UpdatedAt < unchangedSince)
            .ExecuteDeleteAsync(cancellationToken);

    /// <summary>Einzige Stelle, die entscheidet, wer welche Entwürfe sieht.</summary>
    private IQueryable<Configuration> OwnedBy(ConfigurationOwner owner)
    {
        var (userId, guestTokenHash) = owner;

        return dbContext.Configurations.Where(c =>
            (userId != null && c.UserId == userId)
            || (guestTokenHash != null && c.GuestTokenHash == guestTokenHash));
    }
}
