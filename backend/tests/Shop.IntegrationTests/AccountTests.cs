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

    [Fact]
    public async Task Ohne_Anmeldung_kein_Zugriff()
    {
        var response = await fixture.CreateClient().GetAsync("/api/v1/me");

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
}
