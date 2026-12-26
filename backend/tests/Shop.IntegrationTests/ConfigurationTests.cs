using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Shop.Application.Configurator;
using Shop.Application.Identity;
using Xunit;

namespace Shop.IntegrationTests;

/// <summary>Entwürfe speichern und laden, mit den Beispieldaten aus database/seed.</summary>
[Collection(ApiCollection.Name)]
public sealed class ConfigurationTests(ApiFixture fixture)
{
    private const string Configurations = "/api/v1/configurations";
    private const string GuestTokenHeader = "X-Guest-Token";

    private static readonly QuoteRequest Trousers = new(
        "masshose",
        "tweed-braun",
        new() { ["fit"] = "wide", ["hem"] = "cuffed", ["monogram"] = "HK" },
        new() { ["waist"] = 88.04m, ["inseam"] = 81.5m });

    [Fact]
    public async Task Ein_Gast_findet_seinen_Entwurf_wieder()
    {
        var (guest, created) = await CreateAsGuestAsync();

        var loaded = await guest.GetFromJsonAsync<ConfigurationDto>(PathOf(created), ApiFixture.Json);
        var list = await guest.GetFromJsonAsync<List<ConfigurationSummaryDto>>(Configurations, ApiFixture.Json);

        Assert.Equal("tweed-braun", loaded!.FabricCode);
        Assert.Equal("fit=wide,hem=cuffed,monogram=HK", Text(loaded.Options));
        // Maße werden auf Millimeter gerundet.
        Assert.Equal(88.0m, loaded.Measurements["waist"]);
        // 120 Grundpreis, 15 Stoff, 8 Umschlag, 5 Monogramm
        Assert.Equal(148m, loaded.Quote.Total);
        Assert.False(loaded.Quote.IsComplete);
        Assert.Equal(148m, Assert.Single(list!).EstimatedPrice);
    }

    [Fact]
    public async Task Fremde_Entwuerfe_sind_nicht_erreichbar()
    {
        var (_, created) = await CreateAsGuestAsync();
        var (otherGuest, _) = await CreateAsGuestAsync();
        var nobody = fixture.CreateClient();

        Assert.Equal(HttpStatusCode.NotFound, (await nobody.GetAsync(PathOf(created))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherGuest.GetAsync(PathOf(created))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await otherGuest.PutAsJsonAsync(PathOf(created), Trousers)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherGuest.DeleteAsync(PathOf(created))).StatusCode);
    }

    [Fact]
    public async Task Aendern_ersetzt_die_Auswahl_und_Loeschen_entfernt_sie()
    {
        var (guest, created) = await CreateAsGuestAsync();

        var response = await guest.PutAsJsonAsync(PathOf(created), Trousers with
        {
            FabricCode = null,
            Options = new() { ["fit"] = "slim", ["front"] = "flat" },
            Measurements = null
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var loaded = await guest.GetFromJsonAsync<ConfigurationDto>(PathOf(created), ApiFixture.Json);
        Assert.Equal("fit=slim,front=flat", Text(loaded!.Options));
        Assert.Null(loaded.FabricCode);
        Assert.Empty(loaded.Measurements);

        Assert.Equal(HttpStatusCode.NoContent, (await guest.DeleteAsync(PathOf(created))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync(PathOf(created))).StatusCode);
    }

    [Fact]
    public async Task Nach_der_Anmeldung_gehoert_der_Entwurf_dem_Konto()
    {
        var (guest, created) = await CreateAsGuestAsync();
        var customer = await RegisterAsync();

        using var claim = new HttpRequestMessage(HttpMethod.Post, "/api/v1/me/claim-guest");
        claim.Headers.Add(GuestTokenHeader, created.GuestToken);
        Assert.Equal(HttpStatusCode.NoContent, (await customer.SendAsync(claim)).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await customer.GetAsync(PathOf(created))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync(PathOf(created))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await guest.PostAsync("/api/v1/me/claim-guest", null)).StatusCode);
    }

    [Fact]
    public async Task Unbekannte_Antworten_werden_nicht_gespeichert()
    {
        var client = fixture.CreateClient();

        var option = await client.PostAsJsonAsync(
            Configurations, Trousers with { Options = new() { ["fit"] = "gibt-es-nicht" } });
        var measurement = await client.PostAsJsonAsync(
            Configurations, Trousers with { Measurements = new() { ["waist"] = 100_000m } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, option.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, measurement.StatusCode);
    }

    private static string PathOf(CreatedConfigurationDto created) =>
        $"{Configurations}/{created.Configuration.PublicId}";

    private static string Text(IReadOnlyDictionary<string, string?> options) =>
        string.Join(",", options.OrderBy(o => o.Key, StringComparer.Ordinal).Select(o => $"{o.Key}={o.Value}"));

    private async Task<(HttpClient Guest, CreatedConfigurationDto Created)> CreateAsGuestAsync()
    {
        var guest = fixture.CreateClient();
        var response = await guest.PostAsJsonAsync(Configurations, Trousers);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = (await response.Content.ReadFromJsonAsync<CreatedConfigurationDto>(ApiFixture.Json))!;
        guest.DefaultRequestHeaders.Add(GuestTokenHeader, created.GuestToken);
        return (guest, created);
    }

    private async Task<HttpClient> RegisterAsync()
    {
        var client = fixture.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/auth/register",
            new RegisterRequest($"{Guid.NewGuid():N}@example.com", "ein langes Testpasswort", "Test", "Kunde"));
        response.EnsureSuccessStatusCode();

        var tokens = (await response.Content.ReadFromJsonAsync<AuthResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        return client;
    }
}
