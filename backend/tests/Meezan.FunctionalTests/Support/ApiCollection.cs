namespace Meezan.FunctionalTests.Support;

/// <summary>These tests share one host, one clock and one database, so they run one after the other.</summary>
[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiHost>
{
    public const string Name = "api";
}
