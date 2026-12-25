using Meezan.Infrastructure.Persistence.Sql.Hosting;

namespace Meezan.IntegrationTests.Support;

/// <summary>The only databases these tests may create, change and drop.</summary>
internal static class TestDatabases
{
    public const string SqlName = "MeezanDevTest";

    /// <summary>For the test that starts from an earlier migration.</summary>
    public const string MoveName = "MeezanDevTestMove";
    public const string GoldName = "MeezanDevTestGold";
    public const string MongoName = "meezan_dev_test";
    public const string Sql = $"Server=localhost;Database={SqlName};Trusted_Connection=True;TrustServerCertificate=True";
    public const string Mongo = "mongodb://localhost:27017/?serverSelectionTimeoutMS=3000";
    public const string Redis = "127.0.0.1:6390";

    public static StorageOptions Options(string? redis = null) => new() { Sql = Sql, Mongo = Mongo, MongoDatabase = MongoName, Redis = redis };
}
