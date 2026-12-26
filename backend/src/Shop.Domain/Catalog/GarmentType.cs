namespace Shop.Domain.Catalog;

/// <summary>Kleidungsart, z. B. Hose. Bestimmt Stoffverbrauch, Stoffpreise und später die Konfiguration.</summary>
public sealed class GarmentType
{
    public long Id { get; init; }
    public required string Code { get; set; }
    public required string Name { get; set; }

    /// <summary>Stoffverbrauch je Stück in Metern, entscheidet über die Verfügbarkeit.</summary>
    public decimal RequiredFabricMeters { get; set; }
}
