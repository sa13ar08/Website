using Microsoft.Extensions.Diagnostics.HealthChecks;
using Shop.Infrastructure.Persistence;

namespace Shop.Api.Health;

public sealed class DatabaseHealthCheck(ShopDbContext dbContext) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default) =>
        await dbContext.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("SQL Server ist nicht erreichbar.");
}
