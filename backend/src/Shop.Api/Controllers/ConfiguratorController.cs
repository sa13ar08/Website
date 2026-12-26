using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Configurator;

namespace Shop.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1")]
public sealed class ConfiguratorController(IConfiguratorService configuratorService) : ControllerBase
{
    [HttpGet("products/{slug}/configurator")]
    public async Task<ActionResult<ConfiguratorDto>> Get(string slug, CancellationToken cancellationToken) =>
        await configuratorService.GetAsync(slug, cancellationToken);

    /// <summary>Prüft die Auswahl und berechnet den Preis. Speichert nichts.</summary>
    [HttpPost("configurations/quote")]
    public async Task<ActionResult<QuoteDto>> Quote(QuoteRequest request, CancellationToken cancellationToken) =>
        await configuratorService.QuoteAsync(request, cancellationToken);
}
