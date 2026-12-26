using System.ComponentModel.DataAnnotations;
using Shop.Domain.Catalog;

namespace Shop.Application.Catalog;

public enum ProductSort { Recommended, PriceAsc, PriceDesc, Name }

/// <summary>Filter und Seitenangabe für die Produktliste, kommt aus der URL.</summary>
public sealed class ProductQuery
{
    /// <summary>Slug der Kategorie. Unterkategorien sind eingeschlossen.</summary>
    [StringLength(100, ErrorMessage = "Die Kategorie ist ungültig.")]
    public string? Category { get; init; }

    public FabricColor? Color { get; init; }
    public FabricPattern? Pattern { get; init; }

    [Range(0, 100_000, ErrorMessage = "Der Mindestpreis ist ungültig.")]
    public decimal? MinPrice { get; init; }

    [Range(0, 100_000, ErrorMessage = "Der Höchstpreis ist ungültig.")]
    public decimal? MaxPrice { get; init; }

    public ProductSort Sort { get; init; }

    [Range(1, 10_000, ErrorMessage = "Die Seite ist ungültig.")]
    public int Page { get; init; } = 1;

    [Range(1, 60, ErrorMessage = "Es sind 1 bis 60 Produkte je Seite möglich.")]
    public int PageSize { get; init; } = 24;
}

public sealed record CategoryDto(string Slug, string Name, IReadOnlyList<CategoryDto> Children);

/// <summary>FromPrice ist der Preis mit dem günstigsten verfügbaren Stoff.</summary>
public sealed record ProductListItemDto(
    string Slug, string Name, string ShortDescription, string CategorySlug, decimal FromPrice);

public sealed record ProductDetailDto(
    string Slug,
    string Name,
    string ShortDescription,
    string Description,
    string CategorySlug,
    string CategoryName,
    string GarmentType,
    decimal BasePrice,
    decimal FromPrice);

public sealed record FabricMaterialDto(string Name, int Percentage);

/// <summary>Price ist der Grundpreis des Produkts einschließlich Stoffaufschlag.</summary>
public sealed record ProductFabricDto(
    string Code,
    string Name,
    string Description,
    FabricColor Color,
    FabricPattern Pattern,
    int WeightGsm,
    IReadOnlyList<FabricMaterialDto> Materials,
    decimal Surcharge,
    decimal Price,
    bool IsDefault,
    bool IsAvailable);
