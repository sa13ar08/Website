namespace Shop.Domain.Customers;

/// <summary>Länder, in die geliefert wird, mit der Länge ihrer Postleitzahl.</summary>
public static class DeliveryCountries
{
    private static readonly Dictionary<string, int> PostalCodeLengths = new()
    {
        ["AT"] = 4,
        ["DE"] = 5
    };

    public static bool IsSupported(string countryCode) => PostalCodeLengths.ContainsKey(countryCode);

    public static bool IsValidPostalCode(string countryCode, string postalCode) =>
        PostalCodeLengths.TryGetValue(countryCode, out var length)
        && postalCode.Length == length
        && postalCode.All(char.IsAsciiDigit);
}
