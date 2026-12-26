using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Infrastructure.Persistence;

namespace Shop.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "ShopDatabase";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Der Connection String '{ConnectionStringName}' fehlt. " +
                "Lokal steht er in appsettings.Development.json.");
        }

        services.AddDbContext<ShopDbContext>(options => options.UseSqlServer(connectionString));

        return services;
    }
}
