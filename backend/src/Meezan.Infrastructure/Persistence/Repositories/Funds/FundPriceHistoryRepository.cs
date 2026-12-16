using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.NoSql;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Repositories.Funds;

public class FundPriceHistoryRepository : IFundPriceHistoryRepository
{
    private readonly MongoDbContext _mongo;

    public FundPriceHistoryRepository(MongoDbContext mongo)
    {
        _mongo = mongo;
    }

    public async Task<List<FundPriceHistory>> GetByFundIdAsync(int fundId, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return new();

        var docs = await col.Find(x => x.FundId == fundId)
            .SortBy(x => x.Date)
            .ToListAsync(cancellationToken);

        return docs.Select(MapToEntity).ToList();
    }

    public async Task<List<FundPriceHistory>> GetByFundIdAndDateRangeAsync(int fundId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return new();

        var fromUtc = DateTime.SpecifyKind(from, DateTimeKind.Utc);
        var toUtc = DateTime.SpecifyKind(to, DateTimeKind.Utc);
        var docs = await col.Find(x => x.FundId == fundId && x.Date >= fromUtc && x.Date <= toUtc)
            .SortBy(x => x.Date)
            .ToListAsync(cancellationToken);

        return docs.Select(MapToEntity).ToList();
    }

    public async Task<FundPriceHistory?> GetLatestAsync(int fundId, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return null;

        var doc = await col.Find(x => x.FundId == fundId)
            .SortByDescending(x => x.Date)
            .FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : MapToEntity(doc);
    }

    public async Task<FundPriceHistory?> GetByFundIdAndDateAsync(int fundId, DateTime date, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return null;

        var dayStart = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);
        var doc = await col.Find(x => x.FundId == fundId && x.Date >= dayStart && x.Date < dayEnd)
            .FirstOrDefaultAsync(cancellationToken);

        return doc is null ? null : MapToEntity(doc);
    }

    public async Task<DateTime?> GetMaxDateAsync(int fundId, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return null;

        var doc = await col.Find(x => x.FundId == fundId)
            .SortByDescending(x => x.Date)
            .FirstOrDefaultAsync(cancellationToken);

        return doc?.Date;
    }

    public async Task AddRangeAsync(IEnumerable<FundPriceHistory> history, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return;

        var docs = history.Select(h => new Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc
        {
            FundId = h.FundId,
            Date = DateTime.SpecifyKind(h.Date, DateTimeKind.Utc),
            Price = h.Price,
            Change = h.Change,
            Performance = h.Performance,
            CreatedAt = DateTime.SpecifyKind(h.CreatedAt == default ? DateTime.UtcNow : h.CreatedAt, DateTimeKind.Utc)
        }).ToList();

        if (docs.Count > 0)
            await col.InsertManyAsync(docs, cancellationToken: cancellationToken);
    }

    public void UpdateRange(IEnumerable<FundPriceHistory> history)
    {
        var col = _mongo.FundPriceHistories;
        if (col is null) return;

        var writes = new List<WriteModel<Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc>>();
        foreach (var h in history)
        {
            var dt = DateTime.SpecifyKind(h.Date, DateTimeKind.Utc);
            var doc = new Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc
            {
                FundId = h.FundId,
                Date = dt,
                Price = h.Price,
                Change = h.Change,
                Performance = h.Performance,
                CreatedAt = DateTime.SpecifyKind(h.CreatedAt == default ? DateTime.UtcNow : h.CreatedAt, DateTimeKind.Utc)
            };
            var filter = Builders<Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc>.Filter.Eq(x => x.FundId, h.FundId)
                       & Builders<Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc>.Filter.Eq(x => x.Date, dt);
            writes.Add(new ReplaceOneModel<Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc>(filter, doc) { IsUpsert = true });
        }

        if (writes.Count > 0)
            col.BulkWrite(writes);
    }

    private static FundPriceHistory MapToEntity(Meezan.Infrastructure.NoSql.Documents.FundPriceHistoryDoc d) => new()
    {
        FundId = d.FundId,
        Date = d.Date,
        Price = d.Price,
        Change = d.Change,
        Performance = d.Performance,
        CreatedAt = d.CreatedAt
    };
}
