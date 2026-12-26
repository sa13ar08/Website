namespace Shop.Application.Common;

public static class TextExtensions
{
    /// <summary>Entfernt Leerzeichen am Rand; leere Eingaben werden zu null.</summary>
    public static string? TrimToNull(this string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
