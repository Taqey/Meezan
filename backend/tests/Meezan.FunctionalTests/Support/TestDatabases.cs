using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace Meezan.FunctionalTests.Support;

/// <summary>The only two databases these tests create, change and drop.</summary>
public static class TestDatabases
{
    public const string SqlName = "MeezanApiTest";
    public const string MongoName = "meezan_api_test";
    public const string Sql = $"Server=localhost;Database={SqlName};Trusted_Connection=True;TrustServerCertificate=True";
    public const string Mongo = "mongodb://localhost:27017";

    public static MeezanDbContext NewContext() => new(new DbContextOptionsBuilder<MeezanDbContext>().UseMeezanSqlServer(Sql).Options);

    public static async Task CreateAsync()
    {
        LocalHostGuard.EnsureLocal(new() { Sql = Sql, Mongo = Mongo, MongoDatabase = MongoName });
        await DropAsync();
        await using var context = NewContext();
        await context.Database.MigrateAsync();
        await ReferenceRows.AddAsync(context);
        await MarketRows.AddAsync(context, new(new MongoClient(Mongo), MongoName));
    }

    public static async Task DropAsync()
    {
        await using var context = NewContext();
        if (context.Database.GetDbConnection().Database != SqlName) throw new InvalidOperationException("Wrong database.");
        await context.Database.EnsureDeletedAsync();
        await new MongoClient(Mongo).DropDatabaseAsync(MongoName);
    }
}
