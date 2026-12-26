using Shop.Domain.Identity;
using Xunit;

namespace Shop.UnitTests.Domain;

public sealed class RefreshTokenTests
{
    private static readonly DateTime Now = new(2026, 12, 26, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Neues_Token_wird_angenommen() =>
        Assert.Equal(RefreshTokenUse.Accepted, CreateToken().Use(Now));

    [Fact]
    public void Abgelaufenes_Token_wird_abgelehnt() =>
        Assert.Equal(RefreshTokenUse.Rejected, CreateToken().Use(Now.AddDays(30)));

    [Fact]
    public void Gleichzeitige_Verwendung_wird_toleriert()
    {
        var token = CreateToken();
        token.Use(Now);

        Assert.Equal(RefreshTokenUse.Accepted, token.Use(Now.AddSeconds(5)));
    }

    [Fact]
    public void Spaetere_Wiederverwendung_wird_erkannt()
    {
        var token = CreateToken();
        token.Use(Now);

        Assert.Equal(RefreshTokenUse.Reused, token.Use(Now.AddMinutes(5)));
    }

    private static RefreshToken CreateToken() =>
        new(1, Guid.NewGuid(), new string('A', 64), Now, Now.AddDays(30));
}
