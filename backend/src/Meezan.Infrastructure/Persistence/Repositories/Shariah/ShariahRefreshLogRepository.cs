using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.NoSql;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Repositories.Shariah;

public class ShariahRefreshLogRepository : IShariahRefreshLogRepository
{
    private readonly MongoDbContext _mongo;

    public ShariahRefreshLogRepository(MongoDbContext mongo)
    {
        _mongo = mongo;
    }

    public async Task AddAsync(ShariahRefreshLog log, CancellationToken cancellationToken = default)
    {
        var col = _mongo.ShariahRefreshLogs;
        if (col is null) return;

        await col.InsertOneAsync(new Meezan.Infrastructure.NoSql.Documents.ShariahRefreshLogDoc
        {
            RunAt = DateTime.SpecifyKind(log.RunAt == default ? DateTime.UtcNow : log.RunAt, DateTimeKind.Utc),
            PctUpdatedCount = log.PctUpdatedCount,
            SkippedNoValueCount = log.SkippedNoValueCount,
            SkippedNotFoundCount = log.SkippedNotFoundCount,
            StocksFullyRefreshedCount = log.StocksFullyRefreshedCount,
            TriggeredBy = log.TriggeredBy
        }, cancellationToken: cancellationToken);
    }

    public async Task<List<ShariahRefreshLog>> GetRecentLogsAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        var col = _mongo.ShariahRefreshLogs;
        if (col is null) return new();

        var docs = await col.Find(FilterDefinition<Meezan.Infrastructure.NoSql.Documents.ShariahRefreshLogDoc>.Empty)
            .SortByDescending(x => x.RunAt)
            .Limit(count)
            .ToListAsync(cancellationToken);

        return docs.Select(d => new ShariahRefreshLog
        {
            RunAt = d.RunAt,
            PctUpdatedCount = d.PctUpdatedCount,
            SkippedNoValueCount = d.SkippedNoValueCount,
            SkippedNotFoundCount = d.SkippedNotFoundCount,
            StocksFullyRefreshedCount = d.StocksFullyRefreshedCount,
            TriggeredBy = d.TriggeredBy
        }).ToList();
    }
}
