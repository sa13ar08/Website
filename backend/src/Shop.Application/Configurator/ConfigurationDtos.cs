namespace Shop.Application.Configurator;

/// <summary>
/// Gespeicherter Entwurf. Options und Measurements haben dieselbe Form wie in der Anfrage.
/// Quote ist frisch berechnet und meldet auch Optionen, die es inzwischen nicht mehr gibt.
/// </summary>
public sealed record ConfigurationDto(
    Guid PublicId,
    string ProductSlug,
    string? FabricCode,
    IReadOnlyDictionary<string, string?> Options,
    IReadOnlyDictionary<string, decimal> Measurements,
    QuoteDto Quote,
    DateTime UpdatedAt);

/// <summary>GuestToken ist nur gefüllt, wenn für einen neuen Gast eines erzeugt wurde.</summary>
public sealed record CreatedConfigurationDto(ConfigurationDto Configuration, string? GuestToken);

/// <summary>EstimatedPrice ist der ungefähre Preis beim letzten Speichern.</summary>
public sealed record ConfigurationSummaryDto(
    Guid PublicId,
    string ProductSlug,
    string ProductName,
    string? FabricName,
    decimal EstimatedPrice,
    DateTime UpdatedAt);
