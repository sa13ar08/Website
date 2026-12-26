namespace Shop.Domain.Identity;

public enum RefreshTokenUse
{
    /// <summary>Token ist gültig, ein neues darf ausgestellt werden.</summary>
    Accepted,

    /// <summary>Token ist abgelaufen oder die Sitzung wurde beendet.</summary>
    Rejected,

    /// <summary>Token wurde schon verbraucht: Verdacht auf Diebstahl.</summary>
    Reused
}

/// <summary>
/// Ein Refresh-Token gilt nur einmal. Alle Tokens einer Anmeldung teilen sich
/// dieselbe SessionId, damit die ganze Sitzung beendet werden kann.
/// Gespeichert wird nur der Hash, nie das Token selbst.
/// </summary>
public sealed class RefreshToken(
    long userId, Guid sessionId, string tokenHash, DateTime createdAt, DateTime expiresAt)
{
    /// <summary>Erlaubt gleichzeitige Anfragen, die dasselbe Token kurz nacheinander einlösen.</summary>
    public static readonly TimeSpan ReuseTolerance = TimeSpan.FromSeconds(30);

    public long Id { get; private set; }
    public long UserId { get; private set; } = userId;
    public Guid SessionId { get; private set; } = sessionId;
    public string TokenHash { get; private set; } = tokenHash;
    public DateTime CreatedAt { get; private set; } = createdAt;
    public DateTime ExpiresAt { get; private set; } = expiresAt;
    public DateTime? UsedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public RefreshTokenUse Use(DateTime now)
    {
        if (RevokedAt is not null || ExpiresAt <= now)
        {
            return RefreshTokenUse.Rejected;
        }

        if (UsedAt is null)
        {
            UsedAt = now;
            return RefreshTokenUse.Accepted;
        }

        return now - UsedAt <= ReuseTolerance ? RefreshTokenUse.Accepted : RefreshTokenUse.Reused;
    }
}
