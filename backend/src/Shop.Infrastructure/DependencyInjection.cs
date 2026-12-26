using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shop.Application.Appointments;
using Shop.Application.Catalog;
using Shop.Application.Configurator;
using Shop.Application.Customers;
using Shop.Application.Identity;
using Shop.Infrastructure.Identity;
using Shop.Infrastructure.Persistence;
using Shop.Infrastructure.Persistence.Repositories;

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
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<IConfiguratorRepository, ConfiguratorRepository>();
        services.AddScoped<IConfigurationRepository, ConfigurationRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddSingleton(TimeProvider.System);

        return services.AddIdentityAndJwt(configuration);
    }

    private static IServiceCollection AddIdentityAndJwt(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                // Länge schützt besser als erzwungene Sonderzeichen.
                options.Password.RequiredLength = 12;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = ""; // Der Benutzername ist die E-Mail-Adresse.

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

                options.Stores.MaxLengthForKeys = 128;
            })
            .AddRoles<IdentityRole<long>>()
            .AddEntityFrameworkStores<ShopDbContext>();

        // Prüft die Einstellungen beim Start statt erst bei der ersten Anmeldung.
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<TokenFactory>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Issuer,
                    ValidAudience = jwt.Value.Audience,
                    IssuerSigningKey = TokenFactory.CreateKey(jwt.Value.Key),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    RoleClaimType = TokenFactory.RoleClaim,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        return services;
    }
}
