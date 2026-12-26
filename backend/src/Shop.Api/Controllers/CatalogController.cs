using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Application.Catalog;
using Shop.Application.Common;

namespace Shop.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/v1")]
public sealed class CatalogController(ICatalogService catalogService) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories(CancellationToken cancellationToken) =>
        Ok(await catalogService.GetCategoriesAsync(cancellationToken));

    [HttpGet("products")]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> ListProducts(
        [FromQuery] ProductQuery query, CancellationToken cancellationToken) =>
        await catalogService.ListProductsAsync(query, cancellationToken);

    [HttpGet("products/{slug}")]
    public async Task<ActionResult<ProductDetailDto>> GetProduct(
        string slug, CancellationToken cancellationToken) =>
        await catalogService.GetProductAsync(slug, cancellationToken);

    [HttpGet("products/{slug}/fabrics")]
    public async Task<ActionResult<IReadOnlyList<ProductFabricDto>>> ListFabrics(
        string slug, CancellationToken cancellationToken) =>
        Ok(await catalogService.ListFabricsAsync(slug, cancellationToken));
}
