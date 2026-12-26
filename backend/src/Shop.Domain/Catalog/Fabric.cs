namespace Shop.Domain.Catalog;

public enum FabricColor { Black, Grey, White, Beige, Brown, Blue, Green, Red }

public enum FabricPattern { Plain, Melange, Herringbone, Striped, Checked }

public sealed class Fabric
{
    public long Id { get; init; }
    public long FabricPriceGroupId { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

    /// <summary>Farbfamilie für den Filter. Der genaue Farbton steht im Namen.</summary>
    public FabricColor Color { get; set; }

    public FabricPattern Pattern { get; set; }

    /// <summary>Gewicht in Gramm je Quadratmeter.</summary>
    public int WeightGsm { get; set; }

    public decimal StockMeters { get; set; }
    public bool IsActive { get; set; }
    public ICollection<FabricMaterial> Materials { get; init; } = [];
}

public sealed class Material
{
    public long Id { get; init; }
    public required string Name { get; set; }
}

/// <summary>Anteil eines Materials an einem Stoff, z. B. 80 % Schurwolle.</summary>
public sealed class FabricMaterial
{
    public long FabricId { get; init; }
    public long MaterialId { get; init; }
    public Material Material { get; init; } = null!;
    public int Percentage { get; set; }
}
