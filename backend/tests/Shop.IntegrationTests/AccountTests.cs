using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Shop.Application.Customers;
using Shop.Application.Identity;
using Xunit;

namespace Shop.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class AccountTests(ApiFixture fixture)
{
    private const string Password = "ein-langes-testpasswort";
    private const string Addresses = "/api/v1/me/addresses";

    [Theory]
    [InlineData("/api/v1/me")]
    [InlineData(Addresses)]
    public async Task Ohne_Anmeldung_kein_Zugriff(string path)
    {
        var response = await fixture.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Profil_laesst_sich_aendern()
    {
        var (client, _, _) = await RegisterAsync();

        await client.PutAsJsonAsync("/api/v1/me", new UpdateProfileRequest("Anna", "Muster", "+43 1 234567"));
        var profile = await client.GetFromJsonAsync<ProfileDto>("/api/v1/me");

        Assert.Equal("Anna", profile!.FirstName);
        Assert.Equal("+43 1 234567", profile.Phone);
        Assert.Equal(Roles.Customer, Assert.Single(profile.Roles));
    }

    [Fact]
    public async Task Es_gibt_immer_genau_eine_Standardadresse()
    {
        var (client, _, _) = await RegisterAsync();

        var first = await CreateAddressAsync(client, isDefault: false);
        Assert.True(first.IsDefault);

        var second = await CreateAddressAsync(client, isDefault: true);
        var list = await client.GetFromJsonAsync<List<AddressDto>>(Addresses);
        Assert.Equal(second.Id, Assert.Single(list!, a => a.IsDefault).Id);

        await client.DeleteAsync($"{Addresses}/{second.Id}");
        list = await client.GetFromJsonAsync<List<AddressDto>>(Addresses);
        Assert.Equal(first.Id, Assert.Single(list!, a => a.IsDefault).Id);
    }

    [Fact]
    public async Task Fremde_Adressen_sind_nicht_erreichbar()
    {
        var (owner, _, _) = await RegisterAsync();
        var (stranger, _, _) = await RegisterAsync();
        var address = await CreateAddressAsync(owner, isDefault: true);

        var update = await stranger.PutAsJsonAsync($"{Addresses}/{address.Id}", NewAddress(isDefault: true));
        var delete = await stranger.DeleteAsync($"{Addresses}/{address.Id}");

        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Single((await owner.GetFromJsonAsync<List<AddressDto>>(Addresses))!);
    }

    [Fact]
    public async Task Falsche_Postleitzahl_wird_abgelehnt()
    {
        var (client, _, _) = await RegisterAsync();

        var response = await client.PostAsJsonAsync(
            Addresses, NewAddress(isDefault: true) with { PostalCode = "12345" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Passwortwechsel_beendet_alte_Sitzungen()
    {
        var (client, email, tokens) = await RegisterAsync();
        const string newPassword = "ein-anderes-testpasswort";

        var change = await client.PutAsJsonAsync(
            "/api/v1/me/password", new ChangePasswordRequest(Password, newPassword));
        var refresh = await client.PostAsJsonAsync(
            "/api/v1/auth/refresh", new RefreshTokenRequest(tokens.RefreshToken));
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login", new LoginRequest(email, newPassword));

        Assert.Equal(HttpStatusCode.OK, change.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    private async Task<(HttpClient Client, string Email, AuthResponse Tokens)> RegisterAsync()
    {
        var client = fixture.CreateClient();
        var email = $"{Guid.NewGuid():N}@example.com";

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/register", new RegisterRequest(email, Password, "Test", "Kunde"));
        response.EnsureSuccessStatusCode();
        var tokens = (await response.Content.ReadFromJsonAsync<AuthResponse>())!;

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        return (client, email, tokens);
    }

    private static async Task<AddressDto> CreateAddressAsync(HttpClient client, bool isDefault)
    {
        var response = await client.PostAsJsonAsync(Addresses, NewAddress(isDefault));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await response.Content.ReadFromJsonAsync<AddressDto>())!;
    }

    private static SaveAddressRequest NewAddress(bool isDefault) => new(
        "Test", "Kunde", null, "Teststraße 1", null, "1010", "Wien", "AT", isDefault);
}
