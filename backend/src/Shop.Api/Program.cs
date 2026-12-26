using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Shop.Api.Extensions;
using Shop.Api.Health;
using Shop.Api.Middleware;
using Shop.Application.Appointments;
using Shop.Application.Catalog;
using Shop.Application.Configurator;
using Shop.Application.Customers;
using Shop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services
    .AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");

builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IConfiguratorService, ConfiguratorService>();
builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// Öffnungszeiten stehen in appsettings.json. Tippfehler sollen beim Start auffallen, nicht erst
// durch fehlende Termine. Ohne ErrorOnUnknownConfiguration würde z. B. "9 Uhr" still übergangen.
builder.Services.AddOptions<AppointmentSchedule>()
    .BindConfiguration(AppointmentSchedule.SectionName, binder => binder.ErrorOnUnknownConfiguration = true)
    .ValidateDataAnnotations()
    .Validate(
        schedule => TimeZoneInfo.TryFindSystemTimeZoneById(schedule.TimeZone, out _),
        "Appointments:TimeZone ist keine bekannte Zeitzone.")
    .ValidateOnStart();
builder.Services.AddSingleton(services =>
    services.GetRequiredService<IOptions<AppointmentSchedule>>().Value);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApiSecurity();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.MapControllers();

// live: Der Prozess läuft. ready: Auch die Datenbank ist erreichbar.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
app.MapHealthChecks("/health/ready").AllowAnonymous();

app.Run();
