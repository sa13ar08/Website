using Microsoft.EntityFrameworkCore;
using Shop.Application.Configurator;
using Shop.Domain.Configurator;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class ConfiguratorRepository(ShopDbContext dbContext) : IConfiguratorRepository
{
    public Task<ConfigurationTemplate?> GetPublishedTemplateAsync(
        string garmentTypeCode, CancellationToken cancellationToken) =>
        dbContext.ConfigurationTemplates
            .AsNoTracking()
            // Mehrere kleine Abfragen statt einer großen, in der sich Schritte und Maße vervielfachen.
            .AsSplitQuery()
            .Include(t => t.Steps.OrderBy(s => s.SortOrder))
                .ThenInclude(s => s.Groups.OrderBy(g => g.SortOrder))
                .ThenInclude(g => g.Values.OrderBy(v => v.SortOrder))
            .Include(t => t.Exclusions)
            .Include(t => t.Measurements.OrderBy(m => m.SortOrder))
                .ThenInclude(m => m.Definition)
            .Where(t => t.Status == TemplateStatus.Published
                && dbContext.GarmentTypes.Any(g => g.Id == t.GarmentTypeId && g.Code == garmentTypeCode))
            .SingleOrDefaultAsync(cancellationToken);
}
