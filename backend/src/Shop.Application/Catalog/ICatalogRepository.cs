using Shop.Application.Common;
using Shop.Domain.Catalog;

namespace Shop.Application.Catalog;

public interface ICatalogRepository
{
    Task<List<Category>> ListCategoriesAsync(CancellationToken cancellationToken);

    /// <param name="query">Filter, Sortierung und Seite.</param>
    /// <param name="categoryIds">Erlaubte Kategorien oder null für alle.</param>
    /// <param name="cancellationToken">Bricht die Abfrage ab.</param>
    Task<PagedResult<ProductListItemDto>> ListProductsAsync(
        ProductQuery query, IReadOnlyCollection<long>? categoryIds, CancellationToken cancellationToken);

    Task<ProductDetailDto?> GetProductAsync(string slug, CancellationToken cancellationToken);
    Task<List<ProductFabricDto>> ListFabricsAsync(string productSlug, CancellationToken cancellationToken);
}
