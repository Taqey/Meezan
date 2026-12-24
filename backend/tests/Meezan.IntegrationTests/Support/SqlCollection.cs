namespace Meezan.IntegrationTests.Support;

/// <summary>Tests that share the test databases run one after the other.</summary>
[CollectionDefinition(Name)]
public sealed class SqlCollection : ICollectionFixture<SqlDatabase>, ICollectionFixture<MongoDatabase>
{
    public const string Name = "databases";
}
