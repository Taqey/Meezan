using Meezan.Application.Common.Interfaces.NoSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Meezan.Infrastructure.NoSql;

/// <summary>
/// Primary NoSQL store backed by MongoDB Atlas for Time-Series NAV history,
/// stock snapshots, fund similarity graphs ($graphLookup), and TTL sync logs.
/// </summary>
public sealed class MongoMarketStore : IMarketNoSqlStore
{
    private const string NavCollectionName = "fund_nav_history";
    private const string StockCollectionName = "stock_snapshots";
    private const string GraphCollectionName = "fund_graph_nodes";
    private const string AuditCollectionName = "sync_audit_logs";

    private readonly IMongoDatabase? _db;
    private readonly string _databaseName;
    private readonly ILogger<MongoMarketStore> _logger;

    public MongoMarketStore(IConfiguration configuration, ILogger<MongoMarketStore> logger)
    {
        _logger = logger;
        var connStr = configuration["MongoDb:ConnectionString"]?.Trim();
        _databaseName = configuration["MongoDb:DatabaseName"]?.Trim() ?? "meezan_nosql";

        if (!string.IsNullOrWhiteSpace(connStr))
        {
            try
            {
                var settings = MongoClientSettings.FromConnectionString(connStr);
                settings.MaxConnectionPoolSize = 100;
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
                var client = new MongoClient(settings);
                _db = client.GetDatabase(_databaseName);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MongoDB client initialization failed.");
            }
        }
    }

    public async Task<NoSqlHealthStatus> GetHealthAsync(CancellationToken ct = default)
    {
        if (_db is null)
            return new NoSqlHealthStatus(false, false, _databaseName, 0, 0, 0, 0, "MongoDb:ConnectionString not configured.");

        try
        {
            await _db.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: ct);
            var navCount = await _db.GetCollection<BsonDocument>(NavCollectionName).EstimatedDocumentCountAsync(cancellationToken: ct);
            var stockCount = await _db.GetCollection<BsonDocument>(StockCollectionName).EstimatedDocumentCountAsync(cancellationToken: ct);
            var graphCount = await _db.GetCollection<BsonDocument>(GraphCollectionName).EstimatedDocumentCountAsync(cancellationToken: ct);
            var auditCount = await _db.GetCollection<BsonDocument>(AuditCollectionName).EstimatedDocumentCountAsync(cancellationToken: ct);

            return new NoSqlHealthStatus(true, true, _databaseName, navCount, stockCount, graphCount, auditCount);
        }
        catch (Exception ex)
        {
            return new NoSqlHealthStatus(true, false, _databaseName, 0, 0, 0, 0, ex.Message);
        }
    }

    public async Task<List<NoSqlNavPoint>> GetFundNavHistoryAsync(string slug, DateTime? fromUtc = null, CancellationToken ct = default)
    {
        if (_db is null || string.IsNullOrWhiteSpace(slug)) return new();

        var col = _db.GetCollection<NavDoc>(NavCollectionName);
        var filter = Builders<NavDoc>.Filter.Eq(x => x.Slug, slug.Trim());
        if (fromUtc.HasValue)
            filter &= Builders<NavDoc>.Filter.Gte(x => x.Date, fromUtc.Value);

        var docs = await col.Find(filter).SortBy(x => x.Date).ToListAsync(ct);
        return docs.Select(d => new NoSqlNavPoint(d.Date, d.Nav)).ToList();
    }

    public async Task UpsertFundNavHistoryAsync(string slug, IEnumerable<NoSqlNavPoint> points, CancellationToken ct = default)
    {
        if (_db is null || string.IsNullOrWhiteSpace(slug)) return;
        var normalizedSlug = slug.Trim();
        var list = points.ToList();
        if (list.Count == 0) return;

        var col = _db.GetCollection<NavDoc>(NavCollectionName);
        await col.DeleteManyAsync(Builders<NavDoc>.Filter.Eq(x => x.Slug, normalizedSlug), ct);
        var docs = list.Select(p => new NavDoc
        {
            Slug = normalizedSlug,
            Date = DateTime.SpecifyKind(p.Date, DateTimeKind.Utc),
            Nav = p.Nav
        });
        await col.InsertManyAsync(docs, cancellationToken: ct);
    }

    public async Task<List<NoSqlFundGraphNode>> GetSimilarFundsGraphAsync(string slug, int maxDepth = 2, CancellationToken ct = default)
    {
        if (_db is null || string.IsNullOrWhiteSpace(slug)) return new();
        maxDepth = Math.Clamp(maxDepth, 1, 3);

        var col = _db.GetCollection<BsonDocument>(GraphCollectionName);
        var pipeline = new[]
        {
            new BsonDocument("$match", new BsonDocument("slug", slug.Trim())),
            new BsonDocument("$graphLookup", new BsonDocument
            {
                { "from", GraphCollectionName },
                { "startWith", "$similarSlugs" },
                { "connectFromField", "similarSlugs" },
                { "connectToField", "slug" },
                { "as", "network" },
                { "maxDepth", maxDepth - 1 },
                { "depthField", "depth" }
            }),
            new BsonDocument("$project", new BsonDocument
            {
                { "network", 1 },
                { "_id", 0 }
            })
        };

        var root = await col.Aggregate<BsonDocument>(pipeline, cancellationToken: ct).FirstOrDefaultAsync(ct);
        if (root is null || !root.Contains("network") || !root["network"].IsBsonArray)
            return new();

        var results = new List<NoSqlFundGraphNode>();
        foreach (var item in root["network"].AsBsonArray)
        {
            if (!item.IsBsonDocument) continue;
            var doc = item.AsBsonDocument;
            var s = doc.GetValue("slug", "").AsString;
            if (string.Equals(s, slug.Trim(), StringComparison.OrdinalIgnoreCase)) continue;

            results.Add(new NoSqlFundGraphNode(
                Slug: s,
                NameAr: doc.GetValue("nameAr", "").AsString,
                ManagerAr: doc.Contains("managerAr") && !doc["managerAr"].IsBsonNull ? doc["managerAr"].AsString : null,
                LatestNav: ReadDecimal(doc, "latestNav"),
                Return1Y: ReadDecimal(doc, "return1Y"),
                SimilarSlugs: doc.Contains("similarSlugs") && doc["similarSlugs"].IsBsonArray
                    ? doc["similarSlugs"].AsBsonArray.Select(x => x.AsString).ToList()
                    : new(),
                Depth: doc.Contains("depth") ? doc["depth"].ToInt32() + 1 : 1));
        }

        return results.OrderBy(r => r.Depth).ThenByDescending(r => r.Return1Y ?? 0m).ToList();
    }

    public async Task<NoSqlStockSnapshot?> GetStockSnapshotAsync(string ticker, CancellationToken ct = default)
    {
        if (_db is null || string.IsNullOrWhiteSpace(ticker)) return null;
        var col = _db.GetCollection<StockDoc>(StockCollectionName);
        var doc = await col.Find(Builders<StockDoc>.Filter.Eq(x => x.Ticker, ticker.Trim().ToUpperInvariant()))
            .FirstOrDefaultAsync(ct);
        if (doc is null) return null;

        return new NoSqlStockSnapshot(
            doc.Ticker, doc.Price, doc.PeRatio, doc.PegRatio,
            doc.EarningsGrowthPct, doc.RevenueGrowthPct, doc.UpdatedAtUtc);
    }

    public async Task UpsertStockSnapshotsAsync(IEnumerable<NoSqlStockSnapshot> snapshots, CancellationToken ct = default)
    {
        if (_db is null) return;
        var col = _db.GetCollection<StockDoc>(StockCollectionName);
        var writes = new List<WriteModel<StockDoc>>();
        foreach (var s in snapshots)
        {
            var ticker = s.Ticker.Trim().ToUpperInvariant();
            var doc = new StockDoc
            {
                Ticker = ticker,
                Price = s.Price,
                PeRatio = s.PeRatio,
                PegRatio = s.PegRatio,
                EarningsGrowthPct = s.EarningsGrowthPct,
                RevenueGrowthPct = s.RevenueGrowthPct,
                UpdatedAtUtc = s.UpdatedAtUtc
            };
            writes.Add(new ReplaceOneModel<StockDoc>(
                Builders<StockDoc>.Filter.Eq(x => x.Ticker, ticker), doc)
            { IsUpsert = true });
        }
        if (writes.Count > 0)
            await col.BulkWriteAsync(writes, cancellationToken: ct);
    }

    public async Task WriteSyncAuditLogAsync(NoSqlSyncAuditLog log, CancellationToken ct = default)
    {
        if (_db is null) return;
        var col = _db.GetCollection<AuditDoc>(AuditCollectionName);
        await col.InsertOneAsync(new AuditDoc
        {
            Source = log.Source,
            Action = log.Action,
            ItemsAffected = log.ItemsAffected,
            Success = log.Success,
            Message = log.Message,
            CreatedAtUtc = log.CreatedAtUtc
        }, cancellationToken: ct);
    }

    private static decimal? ReadDecimal(BsonDocument doc, string key)
    {
        if (!doc.Contains(key) || doc[key].IsBsonNull) return null;
        return doc[key].BsonType switch
        {
            BsonType.Decimal128 => (decimal)doc[key].AsDecimal128,
            BsonType.Double => (decimal)doc[key].AsDouble,
            BsonType.Int32 => doc[key].AsInt32,
            BsonType.Int64 => doc[key].AsInt64,
            _ => null
        };
    }

    [BsonIgnoreExtraElements]
    private sealed class NavDoc
    {
        [BsonElement("slug")] public string Slug { get; set; } = "";
        [BsonElement("date")] public DateTime Date { get; set; }
        [BsonElement("nav")] public decimal Nav { get; set; }
    }

    [BsonIgnoreExtraElements]
    private sealed class StockDoc
    {
        [BsonElement("ticker")] public string Ticker { get; set; } = "";
        [BsonElement("price")] public decimal? Price { get; set; }
        [BsonElement("peRatio")] public decimal? PeRatio { get; set; }
        [BsonElement("pegRatio")] public decimal? PegRatio { get; set; }
        [BsonElement("earningsGrowthPct")] public decimal? EarningsGrowthPct { get; set; }
        [BsonElement("revenueGrowthPct")] public decimal? RevenueGrowthPct { get; set; }
        [BsonElement("updatedAtUtc")] public DateTime UpdatedAtUtc { get; set; }
    }

    [BsonIgnoreExtraElements]
    private sealed class AuditDoc
    {
        [BsonElement("source")] public string Source { get; set; } = "";
        [BsonElement("action")] public string Action { get; set; } = "";
        [BsonElement("itemsAffected")] public int ItemsAffected { get; set; }
        [BsonElement("success")] public bool Success { get; set; }
        [BsonElement("message")] public string? Message { get; set; }
        [BsonElement("createdAtUtc")] public DateTime CreatedAtUtc { get; set; }
    }
}
