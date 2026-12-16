using Meezan.Infrastructure.NoSql.Documents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Meezan.Infrastructure.NoSql;

/// <summary>
/// Singleton pooled MongoDB client/database context for all Primary NoSQL
/// collections (Time-Series NAVs, fund price histories, similarity links, and TTL logs).
/// </summary>
public sealed class MongoDbContext
{
    public IMongoDatabase? Database { get; }
    public string DatabaseName { get; }

    public MongoDbContext(IConfiguration configuration, ILogger<MongoDbContext> logger)
    {
        var connStr = configuration["MongoDb:ConnectionString"]?.Trim();
        DatabaseName = configuration["MongoDb:DatabaseName"]?.Trim() ?? "meezan_nosql";

        if (!string.IsNullOrWhiteSpace(connStr))
        {
            try
            {
                var settings = MongoClientSettings.FromConnectionString(connStr);
                settings.MaxConnectionPoolSize = 100;
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
                var client = new MongoClient(settings);
                Database = client.GetDatabase(DatabaseName);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "MongoDbContext initialization failed.");
            }
        }
    }

    public IMongoCollection<FundPriceHistoryDoc>? FundPriceHistories =>
        Database?.GetCollection<FundPriceHistoryDoc>("fund_price_histories");

    public IMongoCollection<FundSimilarDoc>? FundSimilars =>
        Database?.GetCollection<FundSimilarDoc>("fund_similars");

    public IMongoCollection<FundSyncLogDoc>? FundSyncLogs =>
        Database?.GetCollection<FundSyncLogDoc>("fund_sync_logs");

    public IMongoCollection<FundSyncLogDetailDoc>? FundSyncLogDetails =>
        Database?.GetCollection<FundSyncLogDetailDoc>("fund_sync_log_details");

    public IMongoCollection<ScrapeRunLogDoc>? ScrapeRunLogs =>
        Database?.GetCollection<ScrapeRunLogDoc>("scrape_run_logs");

    public IMongoCollection<ShariahRefreshLogDoc>? ShariahRefreshLogs =>
        Database?.GetCollection<ShariahRefreshLogDoc>("shariah_refresh_logs");

    public async Task<int> NextIntIdAsync(string counterName, CancellationToken ct = default)
    {
        if (Database is null) return Random.Shared.Next(100000, 999999);
        var counters = Database.GetCollection<BsonDocument>("_counters");
        var filter = Builders<BsonDocument>.Filter.Eq("_id", counterName);
        var update = Builders<BsonDocument>.Update.Inc("seq", 1);
        var opts = new FindOneAndUpdateOptions<BsonDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };
        var doc = await counters.FindOneAndUpdateAsync(filter, update, opts, ct);
        return doc["seq"].ToInt32();
    }
}
