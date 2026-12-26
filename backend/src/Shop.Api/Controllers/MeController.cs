using Microsoft.AspNetCore.Mvc;
using Shop.Api.Extensions;
using Shop.Application.Customers;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1/me")]
public sealed class MeController(IProfileService profileService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get(CancellationToken cancellationToken) =>
        await profileService.GetAsync(User.GetUserId(), cancellationToken);
}
