using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.Data.SqlClient;

namespace Meezan.Publish;

/// <param name="Target">The server's databases. The market of this machine is copied into them.</param>
/// <param name="Write">False only connects and counts.</param>
/// <param name="Indices">Only add the daily closes of the indices that the server misses.</param>
/// <param name="FundPrices">Only add the unit prices of fund-prices-gap.json that the server misses.</param>
/// <param name="Fund">Copy only this fund's visibility, category and details over the ones on the server.</param>
public sealed record PublishOptions(StorageOptions Target, bool Write, string? Fund = null, bool Indices = false, bool FundPrices = false)
{
    public const string WriteFlag = "--i-understand";
    private const string RemoteFlag = "--allow-remote";
    private const string IndicesFlag = "--indices";
    private const string FundPricesFlag = "--fund-prices";
    private const string FundFlag = "--fund=";
    public const string LocalSql = "Server=localhost;Database=MeezanDev;Trusted_Connection=True;TrustServerCertificate=True";
    public const string LocalMongo = "mongodb://localhost:27017";
    public const string LocalMongoDatabase = "meezan_dev";

    public const string Help = """
        Creates the new schema on a server and copies the market and the reference rows of this machine into it.
        Accounts and personal money never leave this machine. When the market there already has rows, only waiting migrations are applied.

        Without a flag it only connects to both sides and counts.
          --i-understand   write to the server
          --allow-remote   accept databases on other machines
          --fund=CODE      only one fund, added when the server does not have it: whether it is shown, its category, description, limits and documents. Its prices stay
          --indices        only the daily closes of the indices the server does not have; what it has stays
          --fund-prices    only the unit prices of November and December 2026 the server does not have

        Connections come from the environment, so they never appear in a command line:
          MeezanStorage__Sql, MeezanStorage__Mongo, MeezanStorage__MongoDatabase
        """;

    public static PublishOptions Read(string[] args, Func<string, string?> environment)
    {
        if (args.FirstOrDefault(x => x is not (WriteFlag or RemoteFlag or IndicesFlag or FundPricesFlag) && !x.StartsWith(FundFlag, StringComparison.Ordinal)) is { } unknown) throw new ArgumentException($"Unknown option {unknown}. Use --help.");
        return new PublishOptions(new StorageOptions
        {
            Sql = Required("MeezanStorage__Sql"),
            Mongo = Required("MeezanStorage__Mongo"),
            MongoDatabase = Required("MeezanStorage__MongoDatabase"),
            AllowRemoteHosts = args.Contains(RemoteFlag)
        }, args.Contains(WriteFlag), args.FirstOrDefault(x => x.StartsWith(FundFlag, StringComparison.Ordinal))?[FundFlag.Length..].ToUpperInvariant(), args.Contains(IndicesFlag), args.Contains(FundPricesFlag));

        string Required(string name) => environment(name) is { Length: > 0 } value ? value : throw new InvalidOperationException($"{name} is not set. Use --help.");
    }

    public void EnsureSafe()
    {
        LocalHostGuard.EnsureLocal(Target);
        if (new SqlConnectionStringBuilder(Target.Sql).InitialCatalog is "" or "MeezanDev") throw new InvalidOperationException("The target must name a database other than MeezanDev.");
        if (Target.MongoDatabase == LocalMongoDatabase) throw new InvalidOperationException("The target must name a MongoDB database other than meezan_dev.");
    }
}
