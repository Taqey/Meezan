using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.Data.SqlClient;

namespace Meezan.Publish;

/// <param name="Target">The server's databases. The market of this machine is copied into them.</param>
/// <param name="Write">False only connects and counts.</param>
public sealed record PublishOptions(StorageOptions Target, bool Write)
{
    public const string WriteFlag = "--i-understand";
    private const string RemoteFlag = "--allow-remote";
    public const string LocalSql = "Server=localhost;Database=MeezanDev;Trusted_Connection=True;TrustServerCertificate=True";
    public const string LocalMongo = "mongodb://localhost:27017";
    public const string LocalMongoDatabase = "meezan_dev";

    public const string Help = """
        Creates the new schema on a server and copies the market and the reference rows of this machine into it.
        Accounts and personal money never leave this machine. Nothing on the server is changed or deleted: it stops when the market there has rows.

        Without a flag it only connects to both sides and counts.
          --i-understand   write to the server
          --allow-remote   accept databases on other machines

        Connections come from the environment, so they never appear in a command line:
          MeezanStorage__Sql, MeezanStorage__Mongo, MeezanStorage__MongoDatabase
        """;

    public static PublishOptions Read(string[] args, Func<string, string?> environment)
    {
        if (args.FirstOrDefault(x => x is not (WriteFlag or RemoteFlag)) is { } unknown) throw new ArgumentException($"Unknown option {unknown}. Use --help.");
        return new PublishOptions(new StorageOptions
        {
            Sql = Required("MeezanStorage__Sql"),
            Mongo = Required("MeezanStorage__Mongo"),
            MongoDatabase = Required("MeezanStorage__MongoDatabase"),
            AllowRemoteHosts = args.Contains(RemoteFlag)
        }, args.Contains(WriteFlag));

        string Required(string name) => environment(name) is { Length: > 0 } value ? value : throw new InvalidOperationException($"{name} is not set. Use --help.");
    }

    public void EnsureSafe()
    {
        LocalHostGuard.EnsureLocal(Target);
        if (new SqlConnectionStringBuilder(Target.Sql).InitialCatalog is "" or "MeezanDev") throw new InvalidOperationException("The target must name a database other than MeezanDev.");
        if (Target.MongoDatabase == LocalMongoDatabase) throw new InvalidOperationException("The target must name a MongoDB database other than meezan_dev.");
    }
}
