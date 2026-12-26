namespace Shop.Domain.Configurator;

public enum TemplateStatus { Draft, Published, Archived }

public enum StepType { Fabric, Options, Measurements }

public enum OptionInput { Choice, Text }

/// <summary>
/// Beschreibt, was Kunden an einer Kleidungsart auswählen und messen.
/// An einer veröffentlichten Vorlage dürfen sich nur Aufpreise ändern, alles andere kommt als neue Version.
/// </summary>
public sealed class ConfigurationTemplate
{
    public long Id { get; init; }
    public long GarmentTypeId { get; init; }
    public int Version { get; init; }
    public TemplateStatus Status { get; set; }
    public ICollection<ConfigurationStep> Steps { get; init; } = [];
    public ICollection<OptionExclusion> Exclusions { get; init; } = [];
    public ICollection<TemplateMeasurement> Measurements { get; init; } = [];
}

public sealed class ConfigurationStep
{
    public long Id { get; init; }
    public long TemplateId { get; init; }
    public StepType Type { get; set; }
    public required string Title { get; set; }
    public int SortOrder { get; set; }
    public ICollection<OptionGroup> Groups { get; init; } = [];
}

/// <summary>Eine Frage an den Kunden, z. B. „Saum“. Der Code ist je Vorlage eindeutig.</summary>
public sealed class OptionGroup
{
    public long Id { get; init; }
    public long StepId { get; init; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Hint { get; set; }
    public OptionInput Input { get; set; }
    public bool IsRequired { get; set; }

    /// <summary>Aufpreis, sobald ein Text eingegeben ist. Bei einer Auswahl steht er bei der Antwort.</summary>
    public decimal TextSurcharge { get; set; }

    /// <summary>Höchstlänge des Textes, bei einer Auswahl leer.</summary>
    public int? TextMaxLength { get; set; }

    public int SortOrder { get; set; }
    public ICollection<OptionValue> Values { get; init; } = [];
}

/// <summary>Eine mögliche Antwort, z. B. „Umschlag“.</summary>
public sealed class OptionValue
{
    public long Id { get; init; }
    public long GroupId { get; init; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal Surcharge { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
}

/// <summary>Zwei Antworten, die nicht zusammenpassen. Gilt in beide Richtungen.</summary>
public sealed class OptionExclusion
{
    public long TemplateId { get; init; }
    public long ValueId { get; init; }
    public long OtherValueId { get; init; }

    /// <summary>Begründung für den Kunden.</summary>
    public required string Message { get; set; }
}

/// <summary>Ein Körpermaß mit Messanleitung, für mehrere Kleidungsarten nutzbar.</summary>
public sealed class MeasurementDefinition
{
    public long Id { get; init; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Instruction { get; set; }
}

/// <summary>Legt fest, welche Maße eine Vorlage braucht und welche Werte möglich sind.</summary>
public sealed class TemplateMeasurement
{
    public long TemplateId { get; init; }
    public long MeasurementDefinitionId { get; init; }
    public MeasurementDefinition Definition { get; init; } = null!;
    public decimal MinCm { get; set; }
    public decimal MaxCm { get; set; }
    public int SortOrder { get; set; }
}
