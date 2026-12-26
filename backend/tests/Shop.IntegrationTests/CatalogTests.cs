using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Shop.Application.Catalog;
using Shop.Application.Common;
using Xunit;

namespace Shop.IntegrationTests;

/// <summary>Verwendet die Beispieldaten aus database/seed/02_demo_catalog.sql.</summary>
[Collection(ApiCollection.Name)]
public sealed class CatalogTests(ApiFixture fixture)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client = fixture.CreateClient();

    [Fact]
    public async Task Katalog_ist_ohne_Anmeldung_lesbar()
    {
        var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("/api/v1/categories", Json);

        Assert.Equal("hosen,maentel,westen", string.Join(",", categories!.Select(c => c.Slug)));
    }

    [Theory]
    [InlineData("", "masshose,massmantel,massweste")]
    [InlineData("?category=maentel", "massmantel")]
    [InlineData("?sort=priceAsc", "massweste,masshose,massmantel")]
    [InlineData("?minPrice=200&maxPrice=300", "masshose")]
    [InlineData("?color=green&pattern=plain", "massmantel")]
    [InlineData("?color=green&pattern=herringbone", "")]
    [InlineData("?page=2&pageSize=2", "massweste")]
    public async Task Produktliste_filtert_und_sortiert(string query, string expectedSlugs)
    {
        var result = await _client.GetFromJsonAsync<PagedResult<ProductListItemDto>>(
            $"/api/v1/products{query}", Json);

        Assert.Equal(expectedSlugs, string.Join(",", result!.Items.Select(p => p.Slug)));
    }

    [Fact]
    public async Task Stoffpreis_ist_Grundpreis_plus_Aufschlag()
    {
        var fabrics = await _client.GetFromJsonAsync<List<ProductFabricDto>>(
            "/api/v1/products/massmantel/fabrics", Json);

        Assert.Equal(620m, Assert.Single(fabrics!, f => f.Code == "flanell-grau").Price);
        Assert.Equal(700m, Assert.Single(fabrics!, f => f.Code == "fischgrat-anthrazit").Price);
        Assert.True(Assert.Single(fabrics!, f => f.IsDefault).IsAvailable);
    }

    [Theory]
    [InlineData("/api/v1/products/gibt-es-nicht")]
    [InlineData("/api/v1/products/gibt-es-nicht/fabrics")]
    [InlineData("/api/v1/products?category=gibt-es-nicht")]
    public async Task Unbekanntes_ergibt_404(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
