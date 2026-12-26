using Shop.Application.Catalog;
using Shop.Application.Common;
using Shop.Domain.Configurator;

namespace Shop.Application.Configurator;

/// <summary>Prüft eine Auswahl und berechnet den ungefähren Preis. Einzige Stelle, an der Preise entstehen.</summary>
public static class QuoteCalculator
{
    public const string FabricField = "fabric";

    public static QuoteDto Calculate(
        ProductDetailDto product,
        IReadOnlyList<ProductFabricDto> fabrics,
        ConfigurationTemplate template,
        QuoteRequest request)
    {
        var items = new List<QuoteItemDto> { new(product.Name, product.BasePrice) };
        var issues = new List<QuoteIssueDto>();

        CheckFabric(fabrics, request.FabricCode.TrimToNull(), items, issues);
        CheckOptions(template, request.Options ?? [], items, issues);
        CheckMeasurements(template, request.Measurements ?? [], issues);

        return new QuoteDto(items, items.Sum(i => i.Amount), issues.Count == 0, issues);
    }

    private static void CheckFabric(
        IReadOnlyList<ProductFabricDto> fabrics, string? code, List<QuoteItemDto> items, List<QuoteIssueDto> issues)
    {
        if (code is null)
        {
            issues.Add(new(FabricField, QuoteIssueCode.Missing, "Bitte wählen Sie einen Stoff."));
            return;
        }

        var fabric = fabrics.FirstOrDefault(f => f.Code == code);

        if (fabric is not { IsAvailable: true })
        {
            issues.Add(new(FabricField, QuoteIssueCode.Unavailable,
                "Dieser Stoff ist zurzeit nicht verfügbar. Bitte wählen Sie einen anderen."));
        }

        if (fabric is not null)
        {
            items.Add(new(fabric.Name, fabric.Surcharge));
        }
    }

    private static void CheckOptions(
        ConfigurationTemplate template,
        Dictionary<string, string?> options,
        List<QuoteItemDto> items,
        List<QuoteIssueDto> issues)
    {
        var groups = template.Steps.SelectMany(s => s.Groups).ToList();
        // Gewählte Antworten mit dem Feld, zu dem sie gehören.
        var chosen = new Dictionary<long, string>();

        foreach (var group in groups)
        {
            var field = $"options.{group.Code}";
            var input = options.GetValueOrDefault(group.Code).TrimToNull();

            if (input is null)
            {
                if (group.IsRequired)
                {
                    issues.Add(new(field, QuoteIssueCode.Missing, $"{group.Name}: Bitte treffen Sie eine Auswahl."));
                }
            }
            else if (group.Input == OptionInput.Text)
            {
                if (input.Length > group.TextMaxLength || input.Any(char.IsControl))
                {
                    issues.Add(new(field, QuoteIssueCode.TextInvalid,
                        $"{group.Name}: Bitte höchstens {group.TextMaxLength} Zeichen eingeben."));
                }

                AddSurcharge(items, $"{group.Name}: {input}", group.TextSurcharge);
            }
            else if (group.Values.FirstOrDefault(v => v.Code == input) is { } value)
            {
                chosen.Add(value.Id, field);
                AddSurcharge(items, $"{group.Name}: {value.Name}", value.Surcharge);
            }
            else
            {
                issues.Add(new(field, QuoteIssueCode.Unavailable,
                    $"{group.Name}: Diese Auswahl gibt es nicht mehr. Bitte wählen Sie neu."));
            }
        }

        foreach (var exclusion in template.Exclusions)
        {
            if (chosen.ContainsKey(exclusion.ValueId) && chosen.TryGetValue(exclusion.OtherValueId, out var field))
            {
                issues.Add(new(field, QuoteIssueCode.Excluded, exclusion.Message));
            }
        }

        // Kommt vor, wenn eine Frage in einer neueren Vorlage entfallen ist.
        foreach (var code in options.Keys.Except(groups.Select(g => g.Code)))
        {
            issues.Add(new($"options.{code}", QuoteIssueCode.Unavailable, "Diese Option gibt es nicht mehr."));
        }
    }

    private static void CheckMeasurements(
        ConfigurationTemplate template, Dictionary<string, decimal> measurements, List<QuoteIssueDto> issues)
    {
        foreach (var measurement in template.Measurements)
        {
            var definition = measurement.Definition;
            var field = $"measurements.{definition.Code}";

            if (!measurements.TryGetValue(definition.Code, out var cm))
            {
                issues.Add(new(field, QuoteIssueCode.Missing, $"{definition.Name}: Bitte geben Sie das Maß an."));
            }
            else if (cm < measurement.MinCm || cm > measurement.MaxCm)
            {
                issues.Add(new(field, QuoteIssueCode.OutOfRange,
                    $"{definition.Name}: Möglich sind {measurement.MinCm:0.#} bis {measurement.MaxCm:0.#} cm. " +
                    "Bitte messen Sie noch einmal nach."));
            }
        }
    }

    private static void AddSurcharge(List<QuoteItemDto> items, string label, decimal amount)
    {
        if (amount > 0)
        {
            items.Add(new(label, amount));
        }
    }
}
