using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.AuditLogs.Queries.GetAudit;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Audit;

internal sealed class AuditReadService(MeezanMongoContext mongo) : IAuditReadService
{
    public async Task<PageDto<AdminAuditDto>> GetAsync(
        string? entity = null,
        string? entityId = null,
        string? action = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var builder = Builders<AuditLogDocument>.Filter;
        var filters = new List<FilterDefinition<AuditLogDocument>>();

        if (!string.IsNullOrWhiteSpace(entity))
            filters.Add(builder.Eq(a => a.Entity, entity.Trim()));

        if (!string.IsNullOrWhiteSpace(entityId))
            filters.Add(builder.Eq(a => a.EntityId, entityId.Trim()));

        if (!string.IsNullOrWhiteSpace(action))
        {
            switch (action.Trim().ToLowerInvariant())
            {
                case "created":
                    filters.Add(builder.And(builder.Eq(a => a.Before, null), builder.Ne(a => a.After, null)));
                    break;
                case "deleted":
                    filters.Add(builder.And(builder.Ne(a => a.Before, null), builder.Eq(a => a.After, null)));
                    break;
                case "updated":
                    filters.Add(builder.And(builder.Ne(a => a.Before, null), builder.Ne(a => a.After, null)));
                    break;
            }
        }

        if (from.HasValue)
            filters.Add(builder.Gte(a => a.ChangedAt, from.Value));

        if (to.HasValue)
            filters.Add(builder.Lte(a => a.ChangedAt, to.Value));

        var filter = filters.Count == 0 ? builder.Empty : builder.And(filters);
        var total = await mongo.AuditLogs.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var docs = await mongo.AuditLogs.Find(filter).SortByDescending(a => a.ChangedAt).Skip((page - 1) * pageSize).Limit(pageSize)
            .ToListAsync(cancellationToken);
        var rows = docs.Select(ToDto).ToList();
        return new(rows, page, pageSize, (int)total);
    }

    private static AdminAuditDto ToDto(AuditLogDocument a) => new(
        a.EntityId,
        a.ChangedBy,
        a.ChangedAt,
        a.Before,
        a.After,
        a.Entity,
        a.Before is null ? "created" : a.After is null ? "deleted" : "updated");
}
