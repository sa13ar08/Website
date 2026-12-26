using Shop.Application.Common;
using Shop.Application.Configurator;
using Shop.Domain.Configurator;
using Xunit;

namespace Shop.UnitTests.Configurator;

public sealed class ConfigurationTests
{
    [Fact]
    public void Antworten_werden_geaendert_ergaenzt_und_entfernt()
    {
        var draft = new Configuration();
        draft.SetSelections([Choice(group: 1, value: 10), Choice(group: 2, value: 20)]);
        var kept = draft.Selections.Single(s => s.OptionGroupId == 1);

        draft.SetSelections([Choice(group: 1, value: 11), Choice(group: 3, value: 30)]);

        Assert.Equal("1:11,3:30", string.Join(",",
            draft.Selections.OrderBy(s => s.OptionGroupId).Select(s => $"{s.OptionGroupId}:{s.OptionValueId}")));
        // Dasselbe Objekt: Die Zeile wird geändert, nicht gelöscht und neu angelegt.
        Assert.Same(kept, draft.Selections.Single(s => s.OptionGroupId == 1));
    }

    [Fact]
    public void Masse_werden_geaendert_und_entfernt()
    {
        var draft = new Configuration();
        draft.SetMeasurements([Measurement(1, 88m), Measurement(2, 104m)]);

        draft.SetMeasurements([Measurement(1, 89.5m)]);

        Assert.Equal(89.5m, Assert.Single(draft.Measurements).ValueCm);
    }

    [Theory]
    [InlineData("")]
    [InlineData("geheim")]
    [InlineData("ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ")]
    public void Ungueltige_Gast_Tokens_gelten_als_unbekannt(string token) =>
        Assert.True(ConfigurationOwner.From(null, token).IsUnknown);

    [Fact]
    public void Gespeichert_wird_nur_der_Hash_des_Gast_Tokens()
    {
        var token = SecretToken.Create();

        var owner = ConfigurationOwner.From(null, token);

        Assert.False(owner.IsUnknown);
        Assert.NotEqual(token, owner.GuestTokenHash);
    }

    private static ConfigurationSelection Choice(long group, long value) =>
        new() { OptionGroupId = group, OptionValueId = value };

    private static ConfigurationMeasurement Measurement(long definition, decimal cm) =>
        new() { MeasurementDefinitionId = definition, ValueCm = cm };
}
