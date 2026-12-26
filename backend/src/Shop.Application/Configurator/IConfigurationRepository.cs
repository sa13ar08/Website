using Shop.Application.Common;
using Shop.Domain.Configurator;

namespace Shop.Application.Configurator;

/// <summary>Wer einen Entwurf sehen darf: das angemeldete Konto oder der Gast mit dem passenden Token.</summary>
public sealed record ConfigurationOwner(long? UserId, string? GuestTokenHash)
{
    public bool IsUnknown => UserId is null && GuestTokenHash is null;

    public static ConfigurationOwner From(long? userId, string? guestToken) =>
        new(userId, SecretToken.IsWellFormed(guestToken) ? SecretToken.Hash(guestToken!) : null);
}

public interface IConfigurationRepository
{
    /// <summary>Lädt den Entwurf mit allen Angaben. Fremde Entwürfe werden wie fehlende behandelt.</summary>
    Task<Configuration?> FindAsync(
        Guid publicId, ConfigurationOwner owner, CancellationToken cancellationToken);

    /// <summary>Alle Entwürfe, der zuletzt geänderte zuerst.</summary>
    Task<List<ConfigurationSummaryDto>> ListAsync(ConfigurationOwner owner, CancellationToken cancellationToken);

    Task<int> CountAsync(ConfigurationOwner owner, CancellationToken cancellationToken);
    Task<long> GetProductIdAsync(string slug, CancellationToken cancellationToken);
    Task<long> GetFabricIdAsync(string code, CancellationToken cancellationToken);

    /// <summary>Speichert einen neuen oder geänderten Entwurf.</summary>
    Task SaveAsync(Configuration configuration, CancellationToken cancellationToken);

    Task DeleteAsync(Configuration configuration, CancellationToken cancellationToken);

    /// <summary>Überträgt alle Entwürfe eines Gasts auf ein Konto.</summary>
    Task ClaimAsync(string guestTokenHash, long userId, CancellationToken cancellationToken);

    /// <summary>Löscht Entwürfe von Gästen, die seit dem Zeitpunkt nicht mehr geändert wurden.</summary>
    Task DeleteGuestDraftsAsync(DateTime unchangedSince, CancellationToken cancellationToken);
}
