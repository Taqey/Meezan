using Meezan.Infrastructure.Persistence.Sql.Hosting;

namespace Meezan.Seed;

/// <param name="Repository">Folder that holds backend/ and web/.</param>
/// <param name="MarketData">Folder with the JSON downloaded from the public API. Only read.</param>
/// <param name="Reset">Drop both databases first.</param>
/// <param name="OnlyAddedFunds">Write only the funds of added-funds.json over a filled database.</param>
public sealed record SeedOptions(string Repository, string MarketData, bool Reset, StorageOptions Storage, bool OnlyAddedFunds = false)
{
    private static readonly string[] OwnSqlDatabases = ["MeezanDev", "MeezanDevTest"];
    private static readonly string[] OwnMongoDatabases = ["meezan_dev", "meezan_dev_test"];

    public static SeedOptions Parse(string[] args)
    {
        var repository = FindRepository();
        var data = ValueOf(args, "--data") ?? Path.Combine(repository, "..", "market-data");
        return new SeedOptions(repository, Path.GetFullPath(data), args.Contains("--reset"), new StorageOptions
        {
            Sql = "Server=localhost;Database=MeezanDev;Trusted_Connection=True;TrustServerCertificate=True",
            Mongo = "mongodb://localhost:27017",
            MongoDatabase = "meezan_dev"
        }, args.Contains("--added-funds"));
    }

    public void EnsureSafe()
    {
        EnsureOwnDatabases();
        if (!Directory.Exists(Path.Combine(MarketData, "sd"))) throw new InvalidOperationException($"No market data in {MarketData}. Pass --data <folder>.");
    }

    /// <summary>The machine is shared with other databases, so both the host and the names are checked before anything is touched.</summary>
    public void EnsureOwnDatabases()
    {
        if (Storage.AllowRemoteHosts) throw new InvalidOperationException("The seed tool never works on another machine.");
        LocalHostGuard.EnsureLocal(Storage);
        var sql = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(Storage.Sql).InitialCatalog;
        if (!OwnSqlDatabases.Contains(sql) || !OwnMongoDatabases.Contains(Storage.MongoDatabase)) throw new InvalidOperationException("The seed tool only touches the Meezan development databases.");
    }

    private static string? ValueOf(string[] args, string name)
    {
        var at = Array.IndexOf(args, name);
        return at >= 0 && at + 1 < args.Length ? args[at + 1] : null;
    }

    private static string FindRepository()
    {
        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var folder = new DirectoryInfo(start); folder is not null; folder = folder.Parent)
            {
                if (File.Exists(Path.Combine(folder.FullName, "backend", "Meezan.slnx"))) return folder.FullName;
            }
        }

        throw new InvalidOperationException("Run the tool from inside the repository.");
    }
}
