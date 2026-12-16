using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.NoSql;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Repositories.Funds;

public class FundSyncLogRepository : IFundSyncLogRepository
{
    private readonly MongoDbContext _mongo;

    public FundSyncLogRepository(MongoDbContext mongo)
    {
        _mongo = mongo;
    }

    public FundSyncLog? LastAdded { get; private set; }

    public async Task<FundSyncLog?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSyncLogs;
        if (col is null) return null;

        var doc = await col.Find(FilterDefinition<Meezan.Infrastructure.NoSql.Documents.FundSyncLogDoc>.Empty)
            .SortByDescending(x => x.RunAt)
            .FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : MapToEntity(doc);
    }

    public async Task<(List<FundSyncLog> Items, int TotalCount)> QueryPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSyncLogs;
        if (col is null) return (new(), 0);

        var filter = FilterDefinition<Meezan.Infrastructure.NoSql.Documents.FundSyncLogDoc>.Empty;
        var total = (int)await col.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var docs = await col.Find(filter)
            .SortByDescending(x => x.RunAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        return (docs.Select(MapToEntity).ToList(), total);
    }

    public async Task AddAsync(FundSyncLog log, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSyncLogs;
        if (col is null)
        {
            LastAdded = log;
            return;
        }

        if (log.Id <= 0)
            log.Id = await _mongo.NextIntIdAsync("fund_sync_logs", cancellationToken);

        await col.InsertOneAsync(MapToDoc(log), cancellationToken: cancellationToken);
        LastAdded = log;
    }

    public void Update(FundSyncLog log)
    {
        var col = _mongo.FundSyncLogs;
        if (col is null) return;
        col.ReplaceOne(x => x.Id == log.Id, MapToDoc(log), new ReplaceOptions { IsUpsert = true });
    }

    private static Meezan.Infrastructure.NoSql.Documents.FundSyncLogDoc MapToDoc(FundSyncLog l) => new()
    {
        Id = l.Id,
        RunAt = DateTime.SpecifyKind(l.RunAt == default ? DateTime.UtcNow : l.RunAt, DateTimeKind.Utc),
        FinishedAt = l.FinishedAt.HasValue ? DateTime.SpecifyKind(l.FinishedAt.Value, DateTimeKind.Utc) : null,
        Status = (int)l.Status,
        TotalFunds = l.TotalFunds,
        UpdatedFunds = l.UpdatedFunds,
        FailedFunds = l.FailedFunds,
        SkippedFunds = l.SkippedFunds,
        ErrorSummary = l.ErrorSummary,
        TriggeredBy = l.TriggeredBy,
        Mode = l.Mode,
        DurationSeconds = l.DurationSeconds
    };

    private static FundSyncLog MapToEntity(Meezan.Infrastructure.NoSql.Documents.FundSyncLogDoc d) => new()
    {
        Id = d.Id,
        RunAt = d.RunAt,
        FinishedAt = d.FinishedAt,
        Status = (FundSyncStatus)d.Status,
        TotalFunds = d.TotalFunds,
        UpdatedFunds = d.UpdatedFunds,
        FailedFunds = d.FailedFunds,
        SkippedFunds = d.SkippedFunds,
        ErrorSummary = d.ErrorSummary,
        TriggeredBy = d.TriggeredBy,
        Mode = d.Mode,
        DurationSeconds = d.DurationSeconds
    };
}
