using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Infrastructure.NoSqlV1;
using Meezan.Infrastructure.NoSqlV1.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Outbox;

/// <summary>Does what a message says. Running the same message twice leaves the same result.</summary>
internal sealed class OutboxHandler(IAppCache cache, IPriceSeriesWriter prices, MeezanMongoContext mongo)
{
    public async Task HandleAsync(OutboxRow row, CancellationToken cancellationToken)
    {
        switch (OutboxSerializer.Read(row.Type, row.Payload))
        {
            case CacheTagsChanged change:
                foreach (var tag in change.Tags) await cache.RemoveByTagAsync(tag, cancellationToken);
                break;
            case PricesRecorded recorded:
                await prices.UpsertAsync(recorded.Kind, recorded.Code, recorded.Points, cancellationToken);
                await cache.RemoveByTagAsync(HistoryTag(recorded), cancellationToken);
                break;
            case AuditRecorded audit:
                await WriteAuditAsync(row.Id, audit, cancellationToken);
                break;
        }
    }

    private static string HistoryTag(PricesRecorded recorded) => recorded.Kind switch
    {
        PriceSeriesKind.Stock => CacheTags.Stock(recorded.Code),
        PriceSeriesKind.Fund => CacheTags.Fund(recorded.Code),
        PriceSeriesKind.Index => CacheTags.Indices,
        _ => CacheTags.Assumptions
    };

    private Task WriteAuditAsync(long id, AuditRecorded audit, CancellationToken cancellationToken)
    {
        var document = new AuditLogDocument
        {
            Id = $"outbox:{id}", Entity = audit.Entity, EntityId = audit.EntityId, ChangedBy = audit.ChangedBy,
            Before = audit.Before, After = audit.After, ChangedAt = audit.ChangedAt
        };
        return mongo.AuditLogs.ReplaceOneAsync(x => x.Id == document.Id, document, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}
