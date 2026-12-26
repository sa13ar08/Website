using System.ComponentModel.DataAnnotations;
using Shop.Domain.Configurator;

namespace Shop.Application.Configurator;

/// <summary>Alles, was die Oberfläche zum Gestalten eines Produkts braucht. Stoffe kommen getrennt.</summary>
public sealed record ConfiguratorDto(
    string ProductSlug,
    string ProductName,
    int TemplateVersion,
    IReadOnlyList<ConfiguratorStepDto> Steps,
    IReadOnlyList<ConfiguratorExclusionDto> Exclusions,
    IReadOnlyList<ConfiguratorMeasurementDto> Measurements);

public sealed record ConfiguratorStepDto(
    StepType Type, string Title, IReadOnlyList<ConfiguratorGroupDto> Groups);

public sealed record ConfiguratorGroupDto(
    string Code,
    string Name,
    string? Hint,
    OptionInput Input,
    bool IsRequired,
    decimal TextSurcharge,
    int? TextMaxLength,
    IReadOnlyList<ConfiguratorValueDto> Values);

public sealed record ConfiguratorValueDto(string Code, string Name, decimal Surcharge, bool IsDefault);

/// <summary>Verweist auf eine Antwort über die Codes von Frage und Antwort.</summary>
public sealed record OptionReferenceDto(string GroupCode, string ValueCode);

public sealed record ConfiguratorExclusionDto(OptionReferenceDto Value, OptionReferenceDto Other, string Message);

public sealed record ConfiguratorMeasurementDto(
    string Code, string Name, string Instruction, decimal MinCm, decimal MaxCm);

/// <summary>
/// Bisherige Auswahl eines Kunden, darf unvollständig sein. Dient zum Berechnen und zum Speichern.
/// Options: Code der Frage und Code der Antwort oder eingegebener Text. Measurements: Code und Zentimeter.
/// </summary>
public sealed record QuoteRequest(
    [Required(ErrorMessage = "Bitte ein Produkt angeben.")]
    [StringLength(150, ErrorMessage = "Das Produkt ist ungültig.")]
    string ProductSlug,

    [StringLength(50, ErrorMessage = "Der Stoff ist ungültig.")]
    string? FabricCode,

    [MaxLength(50, ErrorMessage = "Es sind zu viele Optionen angegeben.")]
    Dictionary<string, string?>? Options,

    [MaxLength(50, ErrorMessage = "Es sind zu viele Maße angegeben.")]
    Dictionary<string, decimal>? Measurements);

/// <summary>
/// Total ist ein ungefährer Preis. Den genauen nennt das Geschäft beim Termin.
/// IsComplete bedeutet: Nichts fehlt und alles passt zusammen.
/// </summary>
public sealed record QuoteDto(
    IReadOnlyList<QuoteItemDto> Items,
    decimal Total,
    bool IsComplete,
    IReadOnlyList<QuoteIssueDto> Issues);

public sealed record QuoteItemDto(string Label, decimal Amount);

public enum QuoteIssueCode { Missing, Unavailable, Excluded, TextInvalid, OutOfRange }

/// <summary>Field ist "fabric", "options.CODE" oder "measurements.CODE".</summary>
public sealed record QuoteIssueDto(string Field, QuoteIssueCode Code, string Message);
