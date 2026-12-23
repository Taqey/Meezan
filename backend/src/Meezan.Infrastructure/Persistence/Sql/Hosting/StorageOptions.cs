namespace Meezan.Infrastructure.Persistence.Sql.Hosting;

/// <summary>The <c>MeezanStorage</c> section.</summary>
public sealed class StorageOptions
{
    public const string SectionName = "MeezanStorage";

    /// <summary>SQL Server connection string.</summary>
    public string Sql { get; set; } = string.Empty;

    /// <summary>MongoDB connection string.</summary>
    public string Mongo { get; set; } = string.Empty;
    public string MongoDatabase { get; set; } = string.Empty;

    /// <summary>StackExchange.Redis configuration. Empty means memory only.</summary>
    public string? Redis { get; set; }

    /// <summary>Off by default: storage refuses any host that is not this machine. Only the live server turns it on.</summary>
    public bool AllowRemoteHosts { get; set; }
}
