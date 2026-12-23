namespace Meezan.Storage.Tests.Support;

/// <summary>Tests that share the one test database run one after the other.</summary>
[CollectionDefinition(Name)]
public sealed class SqlCollection : ICollectionFixture<SqlDatabase>
{
    public const string Name = "sql";
}
