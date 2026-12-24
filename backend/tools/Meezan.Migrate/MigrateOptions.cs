using Meezan.Infrastructure.Persistence.Sql.Hosting;
using Microsoft.Data.SqlClient;

namespace Meezan.Migrate;

/// <param name="OldSql">The old database. Only read.</param>
/// <param name="New">Where the new schema is, already created and filled by Meezan.Seed.</param>
/// <param name="Write">False only counts.</param>
public sealed record MigrateOptions(string OldSql, StorageOptions New, bool Write)
{
    public const string WriteFlag = "--i-understand";
    private const string RemoteFlag = "--allow-remote";

    public const string Help = """
        Moves accounts and hand-made changes from the old schema to the new one.

        Without a flag it reads both databases and prints what it would do.
          --i-understand   write to the new database
          --allow-remote   accept databases on other machines (only when the owner asks for the live move)

        Connections come from the environment, so they never appear in a command line:
          MEEZAN_OLD_SQL, MEEZAN_NEW_SQL, MEEZAN_NEW_MONGO, MEEZAN_NEW_MONGO_DATABASE
        """;

    public static MigrateOptions Read(string[] args, Func<string, string?> environment)
    {
        if (args.FirstOrDefault(x => x is not (WriteFlag or RemoteFlag)) is { } unknown) throw new ArgumentException($"Unknown option {unknown}. Use --help.");
        return new MigrateOptions(Required("MEEZAN_OLD_SQL"), new StorageOptions
        {
            Sql = Required("MEEZAN_NEW_SQL"),
            Mongo = Required("MEEZAN_NEW_MONGO"),
            MongoDatabase = Required("MEEZAN_NEW_MONGO_DATABASE"),
            AllowRemoteHosts = args.Contains(RemoteFlag)
        }, args.Contains(WriteFlag));

        string Required(string name) => environment(name) is { Length: > 0 } value ? value : throw new InvalidOperationException($"{name} is not set. Use --help.");
    }

    public void EnsureSafe()
    {
        LocalHostGuard.EnsureLocal(New);
        LocalHostGuard.EnsureLocal(new StorageOptions { Sql = OldSql, Mongo = New.Mongo, AllowRemoteHosts = New.AllowRemoteHosts });
        var (from, to) = (new SqlConnectionStringBuilder(OldSql), new SqlConnectionStringBuilder(New.Sql));
        if (from.InitialCatalog.Length == 0 || to.InitialCatalog.Length == 0) throw new InvalidOperationException("Both connections must name their database.");
        if (string.Equals(from.DataSource, to.DataSource, StringComparison.OrdinalIgnoreCase) && string.Equals(from.InitialCatalog, to.InitialCatalog, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("The old and the new database are the same.");
        }
    }
}
