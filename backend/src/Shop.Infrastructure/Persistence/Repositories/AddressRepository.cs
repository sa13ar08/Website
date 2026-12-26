using Microsoft.EntityFrameworkCore;
using Shop.Application.Customers;
using Shop.Domain.Customers;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class AddressRepository(ShopDbContext dbContext) : IAddressRepository
{
    public Task<List<Address>> ListAsync(long userId, CancellationToken cancellationToken) =>
        dbContext.Addresses
            .AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.Id)
            .ToListAsync(cancellationToken);

    public Task<Address?> FindAsync(long userId, long addressId, CancellationToken cancellationToken) =>
        dbContext.Addresses.SingleOrDefaultAsync(
            a => a.Id == addressId && a.UserId == userId, cancellationToken);

    public async Task SaveAsync(Address address, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        if (address.IsDefault)
        {
            // Zuerst die alte Markierung entfernen, sonst verletzt das Speichern den Unique-Index.
            await dbContext.Addresses
                .Where(a => a.UserId == address.UserId && a.Id != address.Id && a.IsDefault)
                .ExecuteUpdateAsync(update => update.SetProperty(a => a.IsDefault, false), cancellationToken);
        }

        if (address.Id == 0)
        {
            dbContext.Addresses.Add(address);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteAsync(Address address, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.Addresses.Remove(address);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (address.IsDefault)
        {
            var successor = await dbContext.Addresses
                .Where(a => a.UserId == address.UserId)
                .OrderByDescending(a => a.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (successor is not null)
            {
                successor.IsDefault = true;
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }
}
