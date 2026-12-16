using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.NoSql;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Repositories.Funds;

public class FundSyncLogDetailRepository : IFundSyncLogDetailRepository
{
    private readonly MongoDbContext _mongo;

    public FundSyncLogDetailRepository(MongoDbContext mongo)
    {
        _mongo = mongo;
    }

    public async Task AddRangeAsync(IEnumerable<FundSyncLogDetail> details, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSyncLogDetails;
        if (col is null) return;

        var docs = details.Select(d => new Meezan.Infrastructure.NoSql.Documents.FundSyncLogDetailDoc
        {
            FundSyncLogId = d.FundSyncLogId,
            FundId = d.FundId,
            FundCode = d.FundCode,
            Status = (int)d.Status,
            ErrorMessage = d.ErrorMessage,
            AttemptedAt = DateTime.SpecifyKind(d.AttemptedAt == default ? DateTime.UtcNow : d.AttemptedAt, DateTimeKind.Utc)
        }).ToList();

        if (docs.Count > 0)
            await col.InsertManyAsync(docs, cancellationToken: cancellationToken);
    }

    public async Task<List<FundSyncLogDetail>> GetByLogIdAsync(int logId, CancellationToken cancellationToken = default)
    {
        var col = _mongo.FundSyncLogDetails;
        if (col is null) return new();

        var docs = await col.Find(x => x.FundSyncLogId == logId)
            .SortBy(x => x.FundCode)
            .ToListAsync(cancellationToken);

        return docs.Select(d => new FundSyncLogDetail
        {
            FundSyncLogId = d.FundSyncLogId,
            FundId = d.FundId,
            FundCode = d.FundCode,
            Status = (FundSyncDetailStatus)d.Status,
            ErrorMessage = d.ErrorMessage,
            AttemptedAt = d.AttemptedAt
        }).ToList();
    }
}
