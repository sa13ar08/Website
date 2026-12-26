using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shop.Infrastructure.Persistence;
using Xunit;

namespace Shop.IntegrationTests;

/// <summary>
/// Startet die API im Speicher und verwendet eine eigene Testdatenbank auf dem lokalen SQL Server.
/// Die Testdatenbank wird bei jedem Lauf neu angelegt, die normale Datenbank bleibt unberührt.
/// </summary>
public sealed class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    /// <summary>Liest Antworten so, wie die API sie schreibt: Aufzählungen als Text.</summary>
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private const string TestDatabase = "Masskonfektion_Tests";

    // Für einen anderen Server die Umgebungsvariable SHOP_TEST_SERVER setzen.
    private static readonly string ServerName =
        Environment.GetEnvironmentVariable("SHOP_TEST_SERVER") ?? @"localhost\SQLEXPRESS";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting(
            "ConnectionStrings:ShopDatabase",
            $"Server={ServerName};Database={TestDatabase};Trusted_Connection=True;" +
            "Encrypt=True;TrustServerCertificate=True;Connect Timeout=5");
        builder.UseSetting("Jwt:Key", "nur-fuer-tests-kein-echter-schluessel-1234567890");
    }

    public async Task InitializeAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var database = scope.ServiceProvider.GetRequiredService<ShopDbContext>().Database;

        // Sicherung: Niemals eine andere als die Testdatenbank löschen.
        if (database.GetDbConnection().Database != TestDatabase)
        {
            throw new InvalidOperationException("Die Tests sind nicht mit der Testdatenbank verbunden.");
        }

        await database.EnsureDeletedAsync();
        await database.MigrateAsync();

        // Dieselben Skripte wie für die lokale Datenbank, so werden sie bei jedem Lauf mitgetestet.
        foreach (var script in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "Seed")).Order())
        {
            await database.ExecuteSqlRawAsync(await File.ReadAllTextAsync(script));
        }
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;
}
