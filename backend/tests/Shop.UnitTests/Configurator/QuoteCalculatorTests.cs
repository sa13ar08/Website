using Shop.Application.Catalog;
using Shop.Application.Configurator;
using Shop.Domain.Catalog;
using Shop.Domain.Configurator;
using Xunit;

namespace Shop.UnitTests.Configurator;

public sealed class QuoteCalculatorTests
{
    [Fact]
    public void Preis_ist_Grundpreis_plus_Stoff_plus_Optionen()
    {
        var quote = Quote(Options("wide", "pleated", "HK"));

        Assert.Equal(240m + 40m + 10m + 12m, quote.Total);
        Assert.Equal(quote.Total, quote.Items.Sum(i => i.Amount));
        Assert.True(quote.IsComplete);
    }

    [Fact]
    public void Leere_Auswahl_hat_einen_Preis_und_nennt_alles_Fehlende()
    {
        var quote = Quote(options: [], fabric: null, waist: null);

        Assert.Equal(240m, quote.Total);
        Assert.Equal("fabric,options.fit,options.front,measurements.waist", Fields(quote, QuoteIssueCode.Missing));
        Assert.Equal(4, quote.Issues.Count);
    }

    [Theory]
    [InlineData("slim", "pleated", "options.front")]
    [InlineData("slim", "flat", "")]
    [InlineData("wide", "pleated", "")]
    public void Unpassende_Kombinationen_werden_gemeldet(string fit, string front, string expected) =>
        Assert.Equal(expected, Fields(Quote(Options(fit, front)), QuoteIssueCode.Excluded));

    [Theory]
    [InlineData("59.9", "measurements.waist")]
    [InlineData("60", "")]
    [InlineData("150", "")]
    [InlineData("150.1", "measurements.waist")]
    public void Masse_muessen_im_erlaubten_Bereich_liegen(string cm, string expected)
    {
        var waist = decimal.Parse(cm, System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(expected, Fields(Quote(Options(), waist: waist), QuoteIssueCode.OutOfRange));
    }

    [Theory]
    [InlineData("HKM", "")]
    [InlineData("HKMA", "options.monogram")]
    [InlineData("H\nK", "options.monogram")]
    public void Texte_werden_geprueft(string text, string expected) =>
        Assert.Equal(expected, Fields(Quote(Options(monogram: text)), QuoteIssueCode.TextInvalid));

    [Fact]
    public void Entfallenes_wird_gemeldet_statt_uebergangen()
    {
        var options = Options(fit: "gibt-es-nicht");
        options["frueher"] = "ja";

        var quote = Quote(options, fabric: "ausverkauft");

        Assert.Equal("fabric,options.fit,options.frueher", Fields(quote, QuoteIssueCode.Unavailable));
    }

    private static string Fields(QuoteDto quote, QuoteIssueCode code) =>
        string.Join(",", quote.Issues.Where(i => i.Code == code).Select(i => i.Field));

    private static Dictionary<string, string?> Options(
        string fit = "wide", string front = "flat", string? monogram = null) =>
        new() { ["fit"] = fit, ["front"] = front, ["monogram"] = monogram };

    private static QuoteDto Quote(
        Dictionary<string, string?> options, string? fabric = "tweed", decimal? waist = 82m)
    {
        var product = new ProductDetailDto(
            "masshose", "Die Maßhose", "", "", "hosen", "Hosen", "trousers", 240m, 240m);

        return QuoteCalculator.Calculate(
            product,
            [Fabric("tweed", isAvailable: true), Fabric("ausverkauft", isAvailable: false)],
            Template(),
            new QuoteRequest(product.Slug, fabric, options, waist is { } cm ? new() { ["waist"] = cm } : null));
    }

    private static ProductFabricDto Fabric(string code, bool isAvailable) =>
        new(code, code, "", FabricColor.Brown, FabricPattern.Plain, 380, [], 40m, 280m, false, isAvailable);

    private static ConfigurationTemplate Template() => new()
    {
        Steps =
        [
            new ConfigurationStep
            {
                Title = "Schnitt",
                Type = StepType.Options,
                Groups =
                [
                    Choice("fit", Value(1, "slim"), Value(2, "wide")),
                    Choice("front", Value(3, "flat"), Value(4, "pleated", surcharge: 10m)),
                    new OptionGroup
                    {
                        Code = "monogram", Name = "Monogramm",
                        Input = OptionInput.Text, TextMaxLength = 3, TextSurcharge = 12m
                    }
                ]
            }
        ],
        Exclusions = [new OptionExclusion { ValueId = 1, OtherValueId = 4, Message = "Passt nicht." }],
        Measurements =
        [
            new TemplateMeasurement
            {
                Definition = new MeasurementDefinition { Code = "waist", Name = "Taille", Instruction = "" },
                MinCm = 60m,
                MaxCm = 150m
            }
        ]
    };

    private static OptionGroup Choice(string code, params OptionValue[] values) =>
        new() { Code = code, Name = code, IsRequired = true, Values = values };

    private static OptionValue Value(long id, string code, decimal surcharge = 0m) =>
        new() { Id = id, Code = code, Name = code, Surcharge = surcharge };
}
