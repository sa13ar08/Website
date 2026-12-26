using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shop.Api.Extensions;
using Shop.Application.Configurator;

namespace Shop.Api.Controllers;

/// <summary>
/// Entwürfe speichern und laden, mit oder ohne Konto.
/// Gäste weisen sich mit dem Token aus, das sie beim ersten Speichern bekommen.
/// </summary>
[ApiController]
[Route("api/v1/configurations")]
public sealed class ConfigurationsController(IConfigurationService configurationService) : ControllerBase
{
    private const string GuestTokenHeader = "X-Guest-Token";

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ConfigurationSummaryDto>>> List(
        [FromHeader(Name = GuestTokenHeader)] string? guestToken, CancellationToken cancellationToken) =>
        Ok(await configurationService.ListAsync(User.FindUserId(), guestToken, cancellationToken));

    [HttpGet("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ConfigurationDto>> Get(
        Guid publicId,
        [FromHeader(Name = GuestTokenHeader)] string? guestToken,
        CancellationToken cancellationToken) =>
        await configurationService.GetAsync(publicId, User.FindUserId(), guestToken, cancellationToken);

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(ApiSecurityExtensions.DraftRateLimit)]
    [ProducesResponseType<CreatedConfigurationDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CreatedConfigurationDto>> Create(
        QuoteRequest request,
        [FromHeader(Name = GuestTokenHeader)] string? guestToken,
        CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created,
            await configurationService.CreateAsync(User.FindUserId(), guestToken, request, cancellationToken));

    [HttpPut("{publicId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ConfigurationDto>> Update(
        Guid publicId,
        QuoteRequest request,
        [FromHeader(Name = GuestTokenHeader)] string? guestToken,
        CancellationToken cancellationToken) =>
        await configurationService.UpdateAsync(
            publicId, User.FindUserId(), guestToken, request, cancellationToken);

    [HttpDelete("{publicId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(
        Guid publicId,
        [FromHeader(Name = GuestTokenHeader)] string? guestToken,
        CancellationToken cancellationToken)
    {
        await configurationService.DeleteAsync(publicId, User.FindUserId(), guestToken, cancellationToken);
        return NoContent();
    }

    /// <summary>Übernimmt die Entwürfe eines Gasts ins Konto. Braucht als einzige Aktion eine Anmeldung.</summary>
    [HttpPost("~/api/v1/me/claim-guest")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Claim(
        [FromHeader(Name = GuestTokenHeader)] string? guestToken, CancellationToken cancellationToken)
    {
        await configurationService.ClaimAsync(User.GetUserId(), guestToken, cancellationToken);
        return NoContent();
    }
}
