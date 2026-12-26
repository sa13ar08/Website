using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Shop.Api.Middleware;
using Shop.Application.Common.Exceptions;
using Xunit;

namespace Shop.UnitTests.Api;

public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task NotFoundException_ergibt_404_mit_Code()
    {
        var (status, body) = await HandleAsync(
            new NotFoundException("product_not_found", "Das Produkt wurde nicht gefunden."));

        Assert.Equal(404, status);
        Assert.Equal("product_not_found", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task BusinessRuleException_ergibt_422_mit_Meldung()
    {
        var (status, body) = await HandleAsync(
            new BusinessRuleException("option_excluded", "Diese Optionen sind nicht kombinierbar."));

        Assert.Equal(422, status);
        Assert.Equal("Diese Optionen sind nicht kombinierbar.", body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Unerwarteter_Fehler_ergibt_500_ohne_technische_Details()
    {
        var (status, body) = await HandleAsync(new InvalidOperationException("Passwort=geheim"));

        Assert.Equal(500, status);
        Assert.DoesNotContain("geheim", body.GetRawText());
    }

    private static async Task<(int Status, JsonElement Body)> HandleAsync(Exception exception)
    {
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddProblemDetails()
            .BuildServiceProvider();

        var context = new DefaultHttpContext { RequestServices = services };
        using var stream = new MemoryStream();
        context.Response.Body = stream;

        var handler = new GlobalExceptionHandler(
            services.GetRequiredService<IProblemDetailsService>(),
            NullLogger<GlobalExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        using var document = JsonDocument.Parse(stream.ToArray());
        return (context.Response.StatusCode, document.RootElement.Clone());
    }
}
