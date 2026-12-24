using Meezan.Infrastructure.Persistence.Mongo;
using MongoDB.Driver;

namespace Meezan.IntegrationTests.Support;

/// <summary>An empty test database with its indexes, dropped at the end.</summary>
public sealed class MongoDatabase : IAsyncLifetime
{
    private readonly MongoClient _client = new(TestDatabases.Mongo);

    public MeezanMongoContext Context { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _client.DropDatabaseAsync(TestDatabases.MongoName);
        Context = new MeezanMongoContext(_client, TestDatabases.MongoName);
        await Context.EnsureIndexesAsync();
    }

    public Task DisposeAsync() => _client.DropDatabaseAsync(TestDatabases.MongoName);
}
