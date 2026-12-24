using Meezan.Infrastructure.Persistence.Sql.Hosting;

namespace Meezan.IntegrationTests.Hosting;

public sealed class LocalHostGuardTests
{
    private const string LocalMongo = "mongodb://localhost:27017";

    [Theory]
    [InlineData("Server=db.example.com;Database=x", LocalMongo, null)]
    [InlineData("Server=tcp:10.0.0.5,1433;Database=x", LocalMongo, null)]
    [InlineData("Server=localhost.example.com;Database=x", LocalMongo, null)]
    [InlineData("Database=x", LocalMongo, null)]
    [InlineData("Server=localhost", "mongodb+srv://u:p@cluster.example.net/x", null)]
    [InlineData("Server=localhost", "mongodb://localhost,db.example.com/x", null)]
    [InlineData("Server=localhost", LocalMongo, "cache.example.com:6379")]
    public void Refuses_another_machine_and_never_shows_the_secret(string sql, string mongo, string? redis)
    {
        var options = new StorageOptions { Sql = sql + ";Password=s3cret", Mongo = mongo, MongoDatabase = "x", Redis = redis };
        var error = Assert.Throws<InvalidOperationException>(() => LocalHostGuard.EnsureLocal(options));
        Assert.DoesNotContain("s3cret", error.Message);
        Assert.DoesNotContain("example", error.Message);
    }

    [Theory]
    [InlineData("Server=localhost;Database=x")]
    [InlineData("Server=.\\SQLEXPRESS;Database=x")]
    [InlineData("Server=(localdb)\\MSSQLLocalDB;Database=x")]
    [InlineData("Server=tcp:127.0.0.1,1433;Database=x")]
    public void Accepts_this_machine(string sql) =>
        LocalHostGuard.EnsureLocal(new StorageOptions { Sql = sql, Mongo = LocalMongo, MongoDatabase = "x", Redis = "localhost:6390" });
}
