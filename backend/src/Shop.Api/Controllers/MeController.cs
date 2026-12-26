using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shop.Api.Extensions;
using Shop.Application.Customers;
using Shop.Application.Identity;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1/me")]
public sealed class MeController(IProfileService profileService, IAuthService authService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get(CancellationToken cancellationToken) =>
        await profileService.GetAsync(User.GetUserId(), cancellationToken);

    [HttpPut]
    public async Task<ActionResult<ProfileDto>> Update(
        UpdateProfileRequest request, CancellationToken cancellationToken) =>
        await profileService.UpdateAsync(User.GetUserId(), request, cancellationToken);

    [HttpPut("password")]
    [EnableRateLimiting(ApiSecurityExtensions.AuthRateLimit)]
    public async Task<ActionResult<AuthResponse>> ChangePassword(
        ChangePasswordRequest request, CancellationToken cancellationToken) =>
        await authService.ChangePasswordAsync(User.GetUserId(), request, cancellationToken);
}
