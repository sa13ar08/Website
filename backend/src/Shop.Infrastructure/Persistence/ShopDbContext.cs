using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shop.Domain.Appointments;
using Shop.Domain.Catalog;
using Shop.Domain.Configurator;
using Shop.Domain.Customers;
using Shop.Domain.Identity;
using Shop.Infrastructure.Identity;

namespace Shop.Infrastructure.Persistence;

public sealed class ShopDbContext(DbContextOptions<ShopDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<long>, long>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<GarmentType> GarmentTypes => Set<GarmentType>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductFabric> ProductFabrics => Set<ProductFabric>();
    public DbSet<Fabric> Fabrics => Set<Fabric>();
    public DbSet<GarmentFabricPrice> GarmentFabricPrices => Set<GarmentFabricPrice>();
    public DbSet<ConfigurationTemplate> ConfigurationTemplates => Set<ConfigurationTemplate>();
    public DbSet<Configuration> Configurations => Set<Configuration>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Muss zuerst laufen: legt das Modell von ASP.NET Core Identity an.
        base.OnModelCreating(modelBuilder);

        // Übernimmt alle Klassen, die IEntityTypeConfiguration<T> implementieren.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Standards aus dem Datenbankkonzept: DECIMAL(18,2) und DATETIME2(3).
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HavePrecision(3);
    }
}
