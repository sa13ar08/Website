using Xunit;

namespace Shop.IntegrationTests;

/// <summary>Alle Testklassen teilen sich eine API und eine Testdatenbank und laufen nacheinander.</summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFixture>
{
    public const string Name = "Api";
}
