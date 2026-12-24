using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Meezan.Seed;

namespace Meezan.IntegrationTests.Seed;

public sealed class SeedSafetyTests
{
    [Theory]
    [InlineData("Server=db.example.com;Database=MeezanDev", "meezan_dev", false)]
    [InlineData("Server=localhost;Database=CartifyDB", "meezan_dev", false)]
    [InlineData("Server=localhost;Database=MeezanDev", "other", false)]
    [InlineData("Server=localhost;Database=MeezanDev", "meezan_dev", true)]
    public void Refuses_other_machines_and_other_databases(string sql, string mongo, bool allowRemote)
    {
        var storage = new StorageOptions { Sql = sql, Mongo = "mongodb://localhost:27017", MongoDatabase = mongo, AllowRemoteHosts = allowRemote };
        Assert.Throws<InvalidOperationException>(() => new SeedOptions(".", ".", Reset: true, storage).EnsureSafe());
    }
}
