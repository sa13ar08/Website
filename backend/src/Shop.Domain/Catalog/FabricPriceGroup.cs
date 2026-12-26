namespace Shop.Domain.Catalog;

/// <summary>Fasst Stoffe mit gleichem Preisniveau zusammen, z. B. A, B, C.</summary>
public sealed class FabricPriceGroup
{
    public long Id { get; init; }
    public required string Code { get; set; }
}

/// <summary>Aufschlag einer Preisgruppe für eine Kleidungsart. Ein Mantel braucht mehr Stoff als eine Weste.</summary>
public sealed class GarmentFabricPrice
{
    public long GarmentTypeId { get; init; }
    public long FabricPriceGroupId { get; init; }
    public decimal Surcharge { get; set; }
}
