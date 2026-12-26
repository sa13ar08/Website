using Shop.Domain.Configurator;

namespace Shop.Application.Configurator;

public interface IConfiguratorRepository
{
    /// <summary>Lädt die veröffentlichte Vorlage vollständig und fertig sortiert.</summary>
    Task<ConfigurationTemplate?> GetPublishedTemplateAsync(
        string garmentTypeCode, CancellationToken cancellationToken);
}
