namespace Shop.Domain.Catalog;

public sealed class Product
{
    public long Id { get; init; }
    public long CategoryId { get; set; }
    public Category Category { get; init; } = null!;
    public long GarmentTypeId { get; set; }
    public GarmentType GarmentType { get; init; } = null!;
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required string ShortDescription { get; set; }
    public required string Description { get; set; }

    /// <summary>Bruttopreis ohne Stoffaufschlag und Optionen.</summary>
    public decimal BasePrice { get; set; }

    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
    public ICollection<ProductFabric> Fabrics { get; init; } = [];
}

/// <summary>Legt fest, welche Stoffe es für ein Produkt gibt.</summary>
public sealed class ProductFabric
{
    public long ProductId { get; init; }
    public long FabricId { get; init; }
    public Fabric Fabric { get; init; } = null!;
    public bool IsDefault { get; set; }
}
