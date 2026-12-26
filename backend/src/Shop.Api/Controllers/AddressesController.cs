using Microsoft.AspNetCore.Mvc;
using Shop.Api.Extensions;
using Shop.Application.Customers;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/v1/me/addresses")]
public sealed class AddressesController(IAddressService addressService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AddressDto>>> List(CancellationToken cancellationToken) =>
        Ok(await addressService.ListAsync(User.GetUserId(), cancellationToken));

    [HttpPost]
    [ProducesResponseType<AddressDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AddressDto>> Create(
        SaveAddressRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created,
            await addressService.CreateAsync(User.GetUserId(), request, cancellationToken));

    [HttpPut("{id:long}")]
    public async Task<ActionResult<AddressDto>> Update(
        long id, SaveAddressRequest request, CancellationToken cancellationToken) =>
        await addressService.UpdateAsync(User.GetUserId(), id, request, cancellationToken);

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await addressService.DeleteAsync(User.GetUserId(), id, cancellationToken);
        return NoContent();
    }
}
