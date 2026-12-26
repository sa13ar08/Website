using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shop.Api.Extensions;
using Shop.Application.Appointments;

namespace Shop.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1/appointments")]
public sealed class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    [HttpGet("slots")]
    public async Task<ActionResult<IReadOnlyList<AppointmentDayDto>>> ListFree(
        CancellationToken cancellationToken) =>
        Ok(await appointmentService.ListFreeAsync(cancellationToken));

    [HttpPost]
    [EnableRateLimiting(ApiSecurityExtensions.BookingRateLimit)]
    [ProducesResponseType<AppointmentDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AppointmentDto>> Book(
        BookAppointmentRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await appointmentService.BookAsync(request, cancellationToken));
}
