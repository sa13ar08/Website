using Shop.Application.Common;
using Shop.Application.Common.Exceptions;
using Shop.Domain.Catalog;

namespace Shop.Application.Catalog;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<PagedResult<ProductListItemDto>> ListProductsAsync(ProductQuery query, CancellationToken cancellationToken);
    Task<ProductDetailDto> GetProductAsync(string slug, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProductFabricDto>> ListFabricsAsync(string productSlug, CancellationToken cancellationToken);
}

public sealed class CatalogService(ICatalogRepository repository) : ICatalogService
{
    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken) =>
        BuildTree(await repository.ListCategoriesAsync(cancellationToken), parentId: null);

    public async Task<PagedResult<ProductListItemDto>> ListProductsAsync(
        ProductQuery query, CancellationToken cancellationToken)
    {
        if (query.MinPrice > query.MaxPrice)
        {
            throw new BusinessRuleException(
                "price_range_invalid", "Der Mindestpreis darf nicht über dem Höchstpreis liegen.");
        }

        IReadOnlyCollection<long>? categoryIds = null;

        if (query.Category.TrimToNull() is { } slug)
        {
            var categories = await repository.ListCategoriesAsync(cancellationToken);
            var category = categories.Find(c => c.Slug == slug)
                ?? throw new NotFoundException("category_not_found", "Die Kategorie wurde nicht gefunden.");
            categoryIds = WithDescendants(categories, category.Id);
        }

        return await repository.ListProductsAsync(query, categoryIds, cancellationToken);
    }

    public async Task<ProductDetailDto> GetProductAsync(string slug, CancellationToken cancellationToken) =>
        await repository.GetProductAsync(slug, cancellationToken)
        ?? throw new NotFoundException("product_not_found", "Das Produkt wurde nicht gefunden.");

    public async Task<IReadOnlyList<ProductFabricDto>> ListFabricsAsync(
        string productSlug, CancellationToken cancellationToken)
    {
        await GetProductAsync(productSlug, cancellationToken);
        return await repository.ListFabricsAsync(productSlug, cancellationToken);
    }

    private static List<CategoryDto> BuildTree(List<Category> categories, long? parentId) =>
        categories
            .Where(c => c.ParentCategoryId == parentId)
            .Select(c => new CategoryDto(c.Slug, c.Name, BuildTree(categories, c.Id)))
            .ToList();

    private static List<long> WithDescendants(List<Category> categories, long id) =>
        [id, .. categories.Where(c => c.ParentCategoryId == id).SelectMany(c => WithDescendants(categories, c.Id))];
}
