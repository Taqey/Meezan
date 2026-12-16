using Meezan.Application.Common.Interfaces.Repositories.Scraping;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.NoSql;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Repositories.Scraping;

public class ScrapeRunLogRepository : IScrapeRunLogRepository
{
    private readonly MongoDbContext _mongo;

    public ScrapeRunLogRepository(MongoDbContext mongo)
    {
        _mongo = mongo;
    }

    public async Task<ScrapeRunLog> CreateAsync(ScrapeRunLog log, CancellationToken ct = default)
    {
        if (log.Id <= 0)
            log.Id = await _mongo.NextIntIdAsync("scrape_run_logs", ct);

        var col = _mongo.ScrapeRunLogs;
        if (col is not null)
            await col.InsertOneAsync(MapToDoc(log), cancellationToken: ct);

        return log;
    }

    public async Task UpdateAsync(ScrapeRunLog log, CancellationToken ct = default)
    {
        var col = _mongo.ScrapeRunLogs;
        if (col is null) return;
        await col.ReplaceOneAsync(x => x.Id == log.Id, MapToDoc(log), new ReplaceOptions { IsUpsert = true }, ct);
    }

    public async Task<ScrapeRunLog?> GetLatestAsync(CancellationToken ct = default)
    {
        var col = _mongo.ScrapeRunLogs;
        if (col is null) return null;

        var finished = await col.Find(x => x.FinishedAt != null)
            .SortByDescending(x => x.StartedAt)
            .FirstOrDefaultAsync(ct);

        var doc = finished ?? await col.Find(FilterDefinition<Meezan.Infrastructure.NoSql.Documents.ScrapeRunLogDoc>.Empty)
            .SortByDescending(x => x.StartedAt)
            .FirstOrDefaultAsync(ct);

        return doc is null ? null : MapToEntity(doc);
    }

    private static Meezan.Infrastructure.NoSql.Documents.ScrapeRunLogDoc MapToDoc(ScrapeRunLog l) => new()
    {
        Id = l.Id,
        StartedAt = DateTime.SpecifyKind(l.StartedAt == default ? DateTime.UtcNow : l.StartedAt, DateTimeKind.Utc),
        FinishedAt = l.FinishedAt.HasValue ? DateTime.SpecifyKind(l.FinishedAt.Value, DateTimeKind.Utc) : null,
        TriggeredBy = l.TriggeredBy,
        TotalStocks = l.TotalStocks,
        SucceededStocks = l.SucceededStocks,
        FailedStocks = l.FailedStocks,
        ErrorSummary = l.ErrorSummary
    };

    private static ScrapeRunLog MapToEntity(Meezan.Infrastructure.NoSql.Documents.ScrapeRunLogDoc d) => new()
    {
        Id = d.Id,
        StartedAt = d.StartedAt,
        FinishedAt = d.FinishedAt,
        TriggeredBy = d.TriggeredBy,
        TotalStocks = d.TotalStocks,
        SucceededStocks = d.SucceededStocks,
        FailedStocks = d.FailedStocks,
        ErrorSummary = d.ErrorSummary
    };
}
