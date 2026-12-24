using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.AuditLogs.Queries.GetAudit;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Audit;

internal sealed class AuditReadService(MeezanMongoContext mongo) : IAuditReadService
{
    public async Task<PageDto<AdminAuditDto>> GetAsync(string entity, string? entityId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var filter = Builders<AuditLogDocument>.Filter.Where(a => a.Entity == entity && (entityId == null || a.EntityId == entityId));
        var total = await mongo.AuditLogs.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var rows = await mongo.AuditLogs.Find(filter).SortByDescending(a => a.ChangedAt).Skip((page - 1) * pageSize).Limit(pageSize)
            .Project(a => new AdminAuditDto(a.EntityId, a.ChangedBy, a.ChangedAt, a.Before, a.After)).ToListAsync(cancellationToken);
        return new(rows, page, pageSize, (int)total);
    }
}
