using Shop.Domain.Catalog;

namespace Shop.Domain.Configurator;

/// <summary>
/// Gespeicherter Entwurf eines Kunden, darf unvollständig sein.
/// Er gehört entweder einem Konto (UserId) oder einem Gast (GuestTokenHash), nie beiden.
/// </summary>
public sealed class Configuration
{
    public long Id { get; init; }

    /// <summary>Zufällige Kennung für Adressen. Die fortlaufende Id verlässt den Server nie.</summary>
    public Guid PublicId { get; init; }

    public long? UserId { get; set; }

    /// <summary>Nur der Hash. Aus der Datenbank lässt sich das Token des Gasts nicht ablesen.</summary>
    public string? GuestTokenHash { get; set; }

    public long ProductId { get; init; }
    public Product Product { get; init; } = null!;
    public long? FabricId { get; set; }
    public Fabric? Fabric { get; set; }

    /// <summary>Ungefährer Preis beim letzten Speichern, für die Übersicht der Entwürfe.</summary>
    public decimal EstimatedPrice { get; set; }

    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<ConfigurationSelection> Selections { get; init; } = [];
    public ICollection<ConfigurationMeasurement> Measurements { get; init; } = [];

    /// <summary>Ersetzt alle Antworten. Bereits gespeicherte werden geändert statt neu angelegt.</summary>
    public void SetSelections(IReadOnlyCollection<ConfigurationSelection> selections)
    {
        foreach (var old in Selections.Where(o => selections.All(n => n.OptionGroupId != o.OptionGroupId)).ToList())
        {
            Selections.Remove(old);
        }

        foreach (var selection in selections)
        {
            if (Selections.FirstOrDefault(s => s.OptionGroupId == selection.OptionGroupId) is { } existing)
            {
                existing.OptionValueId = selection.OptionValueId;
                existing.TextValue = selection.TextValue;
            }
            else
            {
                Selections.Add(selection);
            }
        }
    }

    /// <summary>Ersetzt alle Maße. Bereits gespeicherte werden geändert statt neu angelegt.</summary>
    public void SetMeasurements(IReadOnlyCollection<ConfigurationMeasurement> measurements)
    {
        foreach (var old in Measurements
            .Where(o => measurements.All(n => n.MeasurementDefinitionId != o.MeasurementDefinitionId))
            .ToList())
        {
            Measurements.Remove(old);
        }

        foreach (var measurement in measurements)
        {
            if (Measurements.FirstOrDefault(
                m => m.MeasurementDefinitionId == measurement.MeasurementDefinitionId) is { } existing)
            {
                existing.ValueCm = measurement.ValueCm;
            }
            else
            {
                Measurements.Add(measurement);
            }
        }
    }
}

/// <summary>Antwort auf eine Frage: entweder eine Auswahl (OptionValueId) oder ein Text (TextValue).</summary>
public sealed class ConfigurationSelection
{
    public long ConfigurationId { get; init; }
    public long OptionGroupId { get; init; }
    public OptionGroup Group { get; init; } = null!;
    public long? OptionValueId { get; set; }
    public OptionValue? Value { get; set; }
    public string? TextValue { get; set; }
}

public sealed class ConfigurationMeasurement
{
    public long ConfigurationId { get; init; }
    public long MeasurementDefinitionId { get; init; }
    public MeasurementDefinition Definition { get; init; } = null!;
    public decimal ValueCm { get; set; }
}
