using Microsoft.EntityFrameworkCore;
using Shop.Application.Catalog;
using Shop.Application.Common;
using Shop.Domain.Catalog;

namespace Shop.Infrastructure.Persistence.Repositories;

public sealed class CatalogRepository(ShopDbContext dbContext) : ICatalogRepository
{
    public Task<List<Category>> ListCategoriesAsync(CancellationToken cancellationToken) =>
        dbContext.Categories
            .AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<ProductListItemDto>> ListProductsAsync(
        ProductQuery query, IReadOnlyCollection<long>? categoryIds, CancellationToken cancellationToken)
    {
        var products = PricedProducts();

        if (categoryIds is not null)
        {
            products = products.Where(x => categoryIds.Contains(x.Product.CategoryId));
        }

        if (query.Color is not null || query.Pattern is not null)
        {
            // Farbe und Muster müssen auf denselben Stoff zutreffen.
            products = products.Where(x => x.Product.Fabrics.Any(pf =>
                pf.Fabric.IsActive
                && (query.Color == null || pf.Fabric.Color == query.Color)
                && (query.Pattern == null || pf.Fabric.Pattern == query.Pattern)));
        }

        if (query.MinPrice is not null)
        {
            products = products.Where(x => x.FromPrice >= query.MinPrice);
        }

        if (query.MaxPrice is not null)
        {
            products = products.Where(x => x.FromPrice <= query.MaxPrice);
        }

        var totalCount = await products.CountAsync(cancellationToken);

        var sorted = query.Sort switch
        {
            ProductSort.PriceAsc => products.OrderBy(x => x.FromPrice),
            ProductSort.PriceDesc => products.OrderByDescending(x => x.FromPrice),
            ProductSort.Name => products.OrderBy(x => x.Product.Name),
            _ => products.OrderBy(x => x.Product.SortOrder)
        };

        var items = await sorted
            // Eindeutige Reihenfolge, sonst könnten Produkte beim Blättern doppelt erscheinen.
            .ThenBy(x => x.Product.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new ProductListItemDto(
                x.Product.Slug,
                x.Product.Name,
                x.Product.ShortDescription,
                x.Product.Category.Slug,
                x.FromPrice!.Value))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductListItemDto>(items, query.Page, query.PageSize, totalCount);
    }

    public Task<ProductDetailDto?> GetProductAsync(string slug, CancellationToken cancellationToken) =>
        PricedProducts()
            .Where(x => x.Product.Slug == slug)
            .Select(x => new ProductDetailDto(
                x.Product.Slug,
                x.Product.Name,
                x.Product.ShortDescription,
                x.Product.Description,
                x.Product.Category.Slug,
                x.Product.Category.Name,
                x.Product.GarmentType.Code,
                x.Product.BasePrice,
                x.FromPrice!.Value))
            .SingleOrDefaultAsync(cancellationToken);

    public Task<List<ProductFabricDto>> ListFabricsAsync(string productSlug, CancellationToken cancellationToken) =>
        (from product in dbContext.Products
         join productFabric in dbContext.ProductFabrics on product.Id equals productFabric.ProductId
         join fabric in dbContext.Fabrics on productFabric.FabricId equals fabric.Id
         join price in dbContext.GarmentFabricPrices
             on new { product.GarmentTypeId, fabric.FabricPriceGroupId }
             equals new { price.GarmentTypeId, price.FabricPriceGroupId }
         where product.Slug == productSlug && product.IsActive && fabric.IsActive
         orderby productFabric.IsDefault descending, price.Surcharge, fabric.Name
         select new ProductFabricDto(
             fabric.Code,
             fabric.Name,
             fabric.Description,
             fabric.Color,
             fabric.Pattern,
             fabric.WeightGsm,
             fabric.Materials
                 .OrderByDescending(m => m.Percentage)
                 .Select(m => new FabricMaterialDto(m.Material.Name, m.Percentage))
                 .ToList(),
             price.Surcharge,
             product.BasePrice + price.Surcharge,
             productFabric.IsDefault,
             fabric.StockMeters >= product.GarmentType.RequiredFabricMeters))
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    /// <summary>
    /// Aktive Produkte mit ihrem Ab-Preis. Produkte ohne aktiven Stoff oder ohne
    /// hinterlegten Stoffpreis fehlen, denn sie wären nicht bestellbar.
    /// </summary>
    private IQueryable<PricedProduct> PricedProducts() =>
        dbContext.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => new PricedProduct
            {
                Product = p,
                FromPrice = p.BasePrice + (
                    from productFabric in dbContext.ProductFabrics
                    join fabric in dbContext.Fabrics on productFabric.FabricId equals fabric.Id
                    join price in dbContext.GarmentFabricPrices
                        on fabric.FabricPriceGroupId equals price.FabricPriceGroupId
                    where productFabric.ProductId == p.Id
                        && fabric.IsActive
                        && price.GarmentTypeId == p.GarmentTypeId
                    select (decimal?)price.Surcharge).Min()
            })
            .Where(x => x.FromPrice != null);

    private sealed class PricedProduct
    {
        public required Product Product { get; init; }
        public decimal? FromPrice { get; init; }
    }
}
