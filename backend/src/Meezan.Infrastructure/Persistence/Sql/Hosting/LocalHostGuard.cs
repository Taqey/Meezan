using Microsoft.Data.SqlClient;
using MongoDB.Driver;
using StackExchange.Redis;

namespace Meezan.Infrastructure.Persistence.Sql.Hosting;

/// <summary>Stops the process before it can reach a database on another machine. Messages never include the connection string.</summary>
public static class LocalHostGuard
{
    private static readonly HashSet<string> LocalNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "localhost", ".", "(local)", "(localdb)", "127.0.0.1", "::1", "[::1]", Environment.MachineName
    };

    public static void EnsureLocal(StorageOptions options)
    {
        if (options.AllowRemoteHosts) return;
        Require("SQL Server", [SqlHost(options.Sql)]);
        Require("MongoDB", MongoUrl.Create(options.Mongo).Servers.Select(server => server.Host));
        if (!string.IsNullOrWhiteSpace(options.Redis))
        {
            Require("Redis", ConfigurationOptions.Parse(options.Redis).EndPoints.Select(RedisHost));
        }
    }

    private static void Require(string server, IEnumerable<string> hosts)
    {
        var list = hosts.ToList();
        if (list.Count == 0 || !list.All(LocalNames.Contains))
        {
            throw new InvalidOperationException($"{server} is not on this machine. Meezan storage only accepts local hosts unless {StorageOptions.SectionName}:{nameof(StorageOptions.AllowRemoteHosts)} is on.");
        }
    }

    private static string SqlHost(string connectionString)
    {
        var source = new SqlConnectionStringBuilder(connectionString).DataSource.Trim();
        if (source.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)) source = source[4..];
        return source.Split('\\', ',')[0].Trim();
    }

    private static string RedisHost(System.Net.EndPoint endPoint) => endPoint switch
    {
        System.Net.DnsEndPoint dns => dns.Host,
        System.Net.IPEndPoint ip => ip.Address.ToString(),
        _ => string.Empty
    };
}
