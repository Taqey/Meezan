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

    [BsonIgnoreExtraElements]
    public sealed class FundPriceHistoryDoc
    {
        [BsonElement("fundId")] public int FundId { get; set; }
        [BsonElement("date")] public DateTime Date { get; set; }
        [BsonElement("price")] public decimal Price { get; set; }
        [BsonElement("change")] public decimal? Change { get; set; }
        [BsonElement("performance")] public decimal? Performance { get; set; }
        [BsonElement("createdAt")] public DateTime CreatedAt { get; set; }
    }

    [BsonIgnoreExtraElements]
    public sealed class FundSimilarDoc
    {
        [BsonElement("fundId")] public int FundId { get; set; }
        [BsonElement("similarFundId")] public int SimilarFundId { get; set; }
        [BsonElement("createdAt")] public DateTime CreatedAt { get; set; }
    }

    [BsonIgnoreExtraElements]
    public sealed class FundSyncLogDoc
    {
        [BsonElement("id")] public int Id { get; set; }
        [BsonElement("runAt")] public DateTime RunAt { get; set; }
        [BsonElement("finishedAt")] public DateTime? FinishedAt { get; set; }
        [BsonElement("status")] public int Status { get; set; }
        [BsonElement("totalFunds")] public int TotalFunds { get; set; }
        [BsonElement("updatedFunds")] public int UpdatedFunds { get; set; }
        [BsonElement("failedFunds")] public int FailedFunds { get; set; }
        [BsonElement("skippedFunds")] public int SkippedFunds { get; set; }
        [BsonElement("errorSummary")] public string? ErrorSummary { get; set; }
        [BsonElement("triggeredBy")] public string TriggeredBy { get; set; } = "Scheduled";
        [BsonElement("mode")] public string Mode { get; set; } = "Full";
        [BsonElement("durationSeconds")] public int DurationSeconds { get; set; }
    }

    [BsonIgnoreExtraElements]
    public sealed class FundSyncLogDetailDoc
    {
        [BsonElement("fundSyncLogId")] public int FundSyncLogId { get; set; }
        [BsonElement("fundId")] public int FundId { get; set; }
        [BsonElement("fundCode")] public string FundCode { get; set; } = "";
        [BsonElement("status")] public int Status { get; set; }
        [BsonElement("errorMessage")] public string? ErrorMessage { get; set; }
        [BsonElement("attemptedAt")] public DateTime AttemptedAt { get; set; }
    }

    [BsonIgnoreExtraElements]
    public sealed class ScrapeRunLogDoc
    {
        [BsonElement("id")] public int Id { get; set; }
        [BsonElement("startedAt")] public DateTime StartedAt { get; set; }
        [BsonElement("finishedAt")] public DateTime? FinishedAt { get; set; }
        [BsonElement("triggeredBy")] public string TriggeredBy { get; set; } = "Scheduled";
        [BsonElement("totalStocks")] public int TotalStocks { get; set; }
        [BsonElement("succeededStocks")] public int SucceededStocks { get; set; }
        [BsonElement("failedStocks")] public int FailedStocks { get; set; }
        [BsonElement("errorSummary")] public string? ErrorSummary { get; set; }
    }

    [BsonIgnoreExtraElements]
    public sealed class ShariahRefreshLogDoc
    {
        [BsonElement("runAt")] public DateTime RunAt { get; set; }
        [BsonElement("pctUpdatedCount")] public int PctUpdatedCount { get; set; }
        [BsonElement("skippedNoValueCount")] public int SkippedNoValueCount { get; set; }
        [BsonElement("skippedNotFoundCount")] public int SkippedNotFoundCount { get; set; }
        [BsonElement("stocksFullyRefreshedCount")] public int StocksFullyRefreshedCount { get; set; }
        [BsonElement("triggeredBy")] public string TriggeredBy { get; set; } = "Scheduled";
    }
}
