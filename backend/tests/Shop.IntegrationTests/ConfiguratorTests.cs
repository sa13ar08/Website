using System.Net;
using System.Net.Http.Json;
using Shop.Application.Catalog;
using Shop.Application.Configurator;
using Shop.Domain.Configurator;
using Xunit;

namespace Shop.IntegrationTests;

/// <summary>Verwendet die Beispieldaten aus database/seed/03_demo_configurator.sql.</summary>
[Collection(ApiCollection.Name)]
public sealed class ConfiguratorTests(ApiFixture fixture)
{
    private readonly HttpClient _client = fixture.CreateClient();

    [Theory]
    [InlineData("masshose")]
    [InlineData("massmantel")]
    [InlineData("massweste")]
    public async Task Die_Vorauswahl_ist_mit_gueltigen_Massen_bestellbar(string slug)
    {
        var configurator = await GetConfiguratorAsync(slug);
        var fabrics = await _client.GetFromJsonAsync<List<ProductFabricDto>>(
            $"/api/v1/products/{slug}/fabrics", ApiFixture.Json);
        var fabric = Assert.Single(fabrics!, f => f.IsDefault);

        var quote = await QuoteAsync(new QuoteRequest(
            slug,
            fabric.Code,
            configurator.Steps
                .SelectMany(s => s.Groups)
                .Where(g => g.Input == OptionInput.Choice)
                .ToDictionary(g => g.Code, g => (string?)g.Values.Single(v => v.IsDefault).Code),
            configurator.Measurements.ToDictionary(m => m.Code, m => m.MinCm)));

        Assert.Equal("", string.Join(" ", quote.Issues.Select(i => i.Message)));
        Assert.True(quote.IsComplete);
        Assert.Equal(fabric.Price, quote.Total);
    }

    [Fact]
    public async Task Schritte_und_Fragen_kommen_in_der_richtigen_Reihenfolge()
    {
        var configurator = await GetConfiguratorAsync("masshose");

        Assert.Equal(
            "Stoff,Schnitt,Details,Persönliches,Maße",
            string.Join(",", configurator.Steps.Select(s => s.Title)));
        Assert.Equal(
            "fit,front,waistband,pockets,hem,monogram",
            string.Join(",", configurator.Steps.SelectMany(s => s.Groups).Select(g => g.Code)));
        Assert.Equal(
            "waist,hip,thigh,inseam",
            string.Join(",", configurator.Measurements.Select(m => m.Code)));
    }

    [Fact]
    public async Task Aufpreise_und_Ausschluesse_wirken()
    {
        var quote = await QuoteAsync(new QuoteRequest(
            "masshose",
            "tweed-braun",
            new() { ["fit"] = "slim", ["front"] = "pleated", ["hem"] = "cuffed", ["monogram"] = "HK" },
            null));

        // 240 Grundpreis, 40 Stoff, 10 Bundfalten, 15 Umschlag, 12 Monogramm
        Assert.Equal(317m, quote.Total);
        Assert.Equal("options.front", Assert.Single(quote.Issues, i => i.Code == QuoteIssueCode.Excluded).Field);
        Assert.False(quote.IsComplete);
    }

    [Fact]
    public async Task Unbekanntes_Produkt_ergibt_404()
    {
        var configurator = await _client.GetAsync("/api/v1/products/gibt-es-nicht/configurator");
        var quote = await _client.PostAsJsonAsync(
            "/api/v1/configurations/quote", new QuoteRequest("gibt-es-nicht", null, null, null));

        Assert.Equal(HttpStatusCode.NotFound, configurator.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, quote.StatusCode);
    }

    private async Task<ConfiguratorDto> GetConfiguratorAsync(string slug) =>
        (await _client.GetFromJsonAsync<ConfiguratorDto>(
            $"/api/v1/products/{slug}/configurator", ApiFixture.Json))!;

    private async Task<QuoteDto> QuoteAsync(QuoteRequest request)
    {
        var response = await _client.PostAsJsonAsync("/api/v1/configurations/quote", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<QuoteDto>(ApiFixture.Json))!;
    }
}
