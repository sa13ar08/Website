using Shop.Application.Catalog;
using Shop.Application.Common.Exceptions;
using Shop.Domain.Configurator;

namespace Shop.Application.Configurator;

/// <summary>Alles, was zum Prüfen einer Auswahl nötig ist.</summary>
public sealed record ConfiguratorData(
    ProductDetailDto Product, IReadOnlyList<ProductFabricDto> Fabrics, ConfigurationTemplate Template);

public interface IConfiguratorService
{
    Task<ConfiguratorDto> GetAsync(string productSlug, CancellationToken cancellationToken);
    Task<QuoteDto> QuoteAsync(QuoteRequest request, CancellationToken cancellationToken);
    Task<ConfiguratorData> LoadAsync(string productSlug, CancellationToken cancellationToken);
}

public sealed class ConfiguratorService(
    ICatalogService catalogService,
    IConfiguratorRepository repository) : IConfiguratorService
{
    public async Task<ConfiguratorDto> GetAsync(string productSlug, CancellationToken cancellationToken)
    {
        var product = await catalogService.GetProductAsync(productSlug, cancellationToken);
        return ToDto(product, await GetTemplateAsync(product, cancellationToken));
    }

    public async Task<QuoteDto> QuoteAsync(QuoteRequest request, CancellationToken cancellationToken)
    {
        var data = await LoadAsync(request.ProductSlug, cancellationToken);
        return QuoteCalculator.Calculate(data.Product, data.Fabrics, data.Template, request);
    }

    public async Task<ConfiguratorData> LoadAsync(string productSlug, CancellationToken cancellationToken)
    {
        var product = await catalogService.GetProductAsync(productSlug, cancellationToken);

        return new ConfiguratorData(
            product,
            await catalogService.ListFabricsAsync(product.Slug, cancellationToken),
            await GetTemplateAsync(product, cancellationToken));
    }

    private async Task<ConfigurationTemplate> GetTemplateAsync(
        ProductDetailDto product, CancellationToken cancellationToken) =>
        await repository.GetPublishedTemplateAsync(product.GarmentType, cancellationToken)
        ?? throw new NotFoundException(
            "configurator_not_found", "Dieses Produkt lässt sich zurzeit nicht online gestalten.");

    private static ConfiguratorDto ToDto(ProductDetailDto product, ConfigurationTemplate template)
    {
        var references = (
            from step in template.Steps
            from groupItem in step.Groups
            from value in groupItem.Values
            select (value.Id, Reference: new OptionReferenceDto(groupItem.Code, value.Code)))
            .ToDictionary(x => x.Id, x => x.Reference);

        return new ConfiguratorDto(
            product.Slug,
            product.Name,
            template.Version,
            template.Steps.Select(ToDto).ToList(),
            template.Exclusions
                .Select(e => new ConfiguratorExclusionDto(
                    references[e.ValueId], references[e.OtherValueId], e.Message))
                .ToList(),
            template.Measurements
                .Select(m => new ConfiguratorMeasurementDto(
                    m.Definition.Code, m.Definition.Name, m.Definition.Instruction, m.MinCm, m.MaxCm))
                .ToList());
    }

    private static ConfiguratorStepDto ToDto(ConfigurationStep step) =>
        new(step.Type, step.Title, step.Groups
            .Select(g => new ConfiguratorGroupDto(
                g.Code, g.Name, g.Hint, g.Input, g.IsRequired, g.TextSurcharge, g.TextMaxLength,
                g.Values
                    .Select(v => new ConfiguratorValueDto(v.Code, v.Name, v.Surcharge, v.IsDefault))
                    .ToList()))
            .ToList());
}
