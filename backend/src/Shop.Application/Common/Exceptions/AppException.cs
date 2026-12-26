namespace Shop.Application.Common.Exceptions;

/// <summary>
/// Basis für erwartbare Fehler. Die Meldung ist für Kunden bestimmt,
/// der Code ist stabil und wird vom Frontend ausgewertet.
/// </summary>
public abstract class AppException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

/// <summary>Anmeldung oder Token ist ungültig (401).</summary>
public sealed class AuthenticationFailedException(string code, string message) : AppException(code, message);

/// <summary>Datensatz existiert nicht oder gehört einem anderen Benutzer (404).</summary>
public sealed class NotFoundException(string code, string message) : AppException(code, message);

/// <summary>Aktion passt nicht zum aktuellen Zustand, z. B. ungültiger Statuswechsel (409).</summary>
public sealed class ConflictException(string code, string message) : AppException(code, message);

/// <summary>Eingabe ist formal gültig, verletzt aber eine fachliche Regel (422).</summary>
public sealed class BusinessRuleException(string code, string message) : AppException(code, message);
