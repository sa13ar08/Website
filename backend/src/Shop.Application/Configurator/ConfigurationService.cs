using Shop.Application.Common;
using Shop.Application.Common.Exceptions;
using Shop.Domain.Configurator;

namespace Shop.Application.Configurator;

public interface IConfigurationService
{
    Task<IReadOnlyList<ConfigurationSummaryDto>> ListAsync(
        long? userId, string? guestToken, CancellationToken cancellationToken);

    Task<ConfigurationDto> GetAsync(
        Guid publicId, long? userId, string? guestToken, CancellationToken cancellationToken);

    Task<CreatedConfigurationDto> CreateAsync(
        long? userId, string? guestToken, QuoteRequest request, CancellationToken cancellationToken);

    Task<ConfigurationDto> UpdateAsync(
        Guid publicId, long? userId, string? guestToken, QuoteRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(Guid publicId, long? userId, string? guestToken, CancellationToken cancellationToken);

    /// <summary>Nach der Anmeldung: Entwürfe, die als Gast entstanden sind, ins Konto übernehmen.</summary>
    Task ClaimAsync(long userId, string? guestToken, CancellationToken cancellationToken);
}

public sealed class ConfigurationService(
    IConfigurationRepository repository,
    IConfiguratorService configuratorService,
    TimeProvider timeProvider) : IConfigurationService
{
    private const int MaxDrafts = 20;

    // Entwürfe enthalten Körpermaße. Ohne Konto werden sie nicht länger als nötig aufbewahrt.
    private const int GuestDraftDays = 90;

    // Größer passt nicht in die Spalte DECIMAL(5,1).
    private const decimal LargestCm = 999.9m;

    public async Task<IReadOnlyList<ConfigurationSummaryDto>> ListAsync(
        long? userId, string? guestToken, CancellationToken cancellationToken)
    {
        var owner = ConfigurationOwner.From(userId, guestToken);
        return owner.IsUnknown ? [] : await repository.ListAsync(owner, cancellationToken);
    }

    public async Task<ConfigurationDto> GetAsync(
        Guid publicId, long? userId, string? guestToken, CancellationToken cancellationToken)
    {
        var draft = await FindAsync(publicId, userId, guestToken, cancellationToken);
        var data = await configuratorService.LoadAsync(draft.Product.Slug, cancellationToken);

        return ToDto(draft, data, new QuoteRequest(
            draft.Product.Slug,
            draft.Fabric?.Code,
            draft.Selections.ToDictionary(s => s.Group.Code, s => s.Value?.Code ?? s.TextValue),
            draft.Measurements.ToDictionary(m => m.Definition.Code, m => m.ValueCm)));
    }

    public async Task<CreatedConfigurationDto> CreateAsync(
        long? userId, string? guestToken, QuoteRequest request, CancellationToken cancellationToken)
    {
        var now = UtcNow();
        var owner = ConfigurationOwner.From(userId, guestToken);
        string? newGuestToken = null;

        if (owner.IsUnknown)
        {
            newGuestToken = SecretToken.Create();
            owner = ConfigurationOwner.From(null, newGuestToken);
        }

        await repository.DeleteGuestDraftsAsync(now.AddDays(-GuestDraftDays), cancellationToken);

        if (await repository.CountAsync(owner, cancellationToken) >= MaxDrafts)
        {
            throw new BusinessRuleException(
                "draft_limit_reached",
                $"Sie haben bereits {MaxDrafts} Entwürfe. Bitte löschen Sie zuerst einen, den Sie nicht mehr brauchen.");
        }

        var data = await configuratorService.LoadAsync(request.ProductSlug, cancellationToken);

        var draft = new Configuration
        {
            PublicId = Guid.NewGuid(),
            UserId = userId,
            GuestTokenHash = userId is null ? owner.GuestTokenHash : null,
            ProductId = await repository.GetProductIdAsync(data.Product.Slug, cancellationToken),
            CreatedAt = now
        };

        return new CreatedConfigurationDto(
            await SaveAsync(draft, data, request, cancellationToken), newGuestToken);
    }

    public async Task<ConfigurationDto> UpdateAsync(
        Guid publicId, long? userId, string? guestToken, QuoteRequest request, CancellationToken cancellationToken)
    {
        var draft = await FindAsync(publicId, userId, guestToken, cancellationToken);

        if (draft.Product.Slug != request.ProductSlug)
        {
            throw new BusinessRuleException(
                "product_mismatch", "Dieser Entwurf gehört zu einem anderen Kleidungsstück.");
        }

        var data = await configuratorService.LoadAsync(request.ProductSlug, cancellationToken);
        return await SaveAsync(draft, data, request, cancellationToken);
    }

    public async Task DeleteAsync(
        Guid publicId, long? userId, string? guestToken, CancellationToken cancellationToken) =>
        await repository.DeleteAsync(
            await FindAsync(publicId, userId, guestToken, cancellationToken), cancellationToken);

    public async Task ClaimAsync(long userId, string? guestToken, CancellationToken cancellationToken)
    {
        if (ConfigurationOwner.From(null, guestToken).GuestTokenHash is { } hash)
        {
            await repository.ClaimAsync(hash, userId, cancellationToken);
        }
    }

    private async Task<Configuration> FindAsync(
        Guid publicId, long? userId, string? guestToken, CancellationToken cancellationToken)
    {
        var owner = ConfigurationOwner.From(userId, guestToken);
        var draft = owner.IsUnknown ? null : await repository.FindAsync(publicId, owner, cancellationToken);

        return draft ?? throw new NotFoundException(
            "configuration_not_found", "Der Entwurf wurde nicht gefunden.");
    }

    private async Task<ConfigurationDto> SaveAsync(
        Configuration draft, ConfiguratorData data, QuoteRequest request, CancellationToken cancellationToken)
    {
        var selection = Clean(data, request);
        var dto = ToDto(draft, data, selection);
        EnsureStorable(dto.Quote);

        draft.FabricId = selection.FabricCode is { } code
            ? await repository.GetFabricIdAsync(code, cancellationToken)
            : null;
        draft.EstimatedPrice = dto.Quote.Total;
        draft.UpdatedAt = UtcNow();
        draft.SetSelections(ToSelections(data.Template, selection.Options!));
        draft.SetMeasurements(ToMeasurements(data.Template, selection.Measurements!));

        await repository.SaveAsync(draft, cancellationToken);
        return dto with { UpdatedAt = draft.UpdatedAt };
    }

    /// <summary>Entfernt leere Antworten und rundet Maße auf Millimeter.</summary>
    private static QuoteRequest Clean(ConfiguratorData data, QuoteRequest request)
    {
        var fabricCode = request.FabricCode.TrimToNull();

        if (fabricCode is not null && data.Fabrics.All(f => f.Code != fabricCode))
        {
            throw new BusinessRuleException("selection_invalid", "Diesen Stoff gibt es für das Kleidungsstück nicht.");
        }

        var options = (request.Options ?? [])
            .Select(o => (o.Key, Value: o.Value.TrimToNull()))
            .Where(o => o.Value is not null)
            .ToDictionary(o => o.Key, o => o.Value);

        var known = data.Template.Measurements.Select(m => m.Definition.Code).ToHashSet();
        var measurements = (request.Measurements ?? [])
            .Where(m => known.Contains(m.Key))
            .ToDictionary(m => m.Key, m => Math.Round(m.Value, 1, MidpointRounding.AwayFromZero));

        if (measurements.Values.Any(cm => cm is <= 0 or > LargestCm))
        {
            throw new BusinessRuleException("measurement_invalid", "Bitte geben Sie die Maße in Zentimetern an.");
        }

        return new QuoteRequest(data.Product.Slug, fabricCode, options, measurements);
    }

    /// <summary>
    /// Fehlendes, unpassende Kombinationen und ungewöhnliche Maße dürfen im Entwurf stehen.
    /// Antworten, die es nicht gibt, lassen sich dagegen nicht speichern.
    /// </summary>
    private static void EnsureStorable(QuoteDto quote)
    {
        var issue = quote.Issues.FirstOrDefault(i =>
            i.Code == QuoteIssueCode.TextInvalid
            || (i.Code == QuoteIssueCode.Unavailable && i.Field != QuoteCalculator.FabricField));

        if (issue is not null)
        {
            throw new BusinessRuleException("selection_invalid", issue.Message);
        }
    }

    private static List<ConfigurationSelection> ToSelections(
        ConfigurationTemplate template, Dictionary<string, string?> options) =>
        template.Steps
            .SelectMany(s => s.Groups)
            .Where(g => options.ContainsKey(g.Code))
            .Select(g => new ConfigurationSelection
            {
                OptionGroupId = g.Id,
                OptionValueId = g.Input == OptionInput.Choice
                    ? g.Values.Single(v => v.Code == options[g.Code]).Id
                    : null,
                TextValue = g.Input == OptionInput.Text ? options[g.Code] : null
            })
            .ToList();

    private static List<ConfigurationMeasurement> ToMeasurements(
        ConfigurationTemplate template, Dictionary<string, decimal> measurements) =>
        template.Measurements
            .Where(m => measurements.ContainsKey(m.Definition.Code))
            .Select(m => new ConfigurationMeasurement
            {
                MeasurementDefinitionId = m.MeasurementDefinitionId,
                ValueCm = measurements[m.Definition.Code]
            })
            .ToList();

    private static ConfigurationDto ToDto(Configuration draft, ConfiguratorData data, QuoteRequest selection) =>
        new(draft.PublicId,
            data.Product.Slug,
            selection.FabricCode,
            selection.Options!,
            selection.Measurements!,
            QuoteCalculator.Calculate(data.Product, data.Fabrics, data.Template, selection),
            draft.UpdatedAt);

    private DateTime UtcNow() => timeProvider.GetUtcNow().UtcDateTime;
}
