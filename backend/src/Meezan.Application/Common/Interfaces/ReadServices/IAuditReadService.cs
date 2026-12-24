using Meezan.Application.Common.Models;
using Meezan.Application.Features.AuditLogs.Queries.GetAudit;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IAuditReadService
{
    /// <summary>Changes of one kind of row, newest first; of one row when an id is given.</summary>
    Task<PageDto<AdminAuditDto>> GetAsync(string entity, string? entityId, int page, int pageSize, CancellationToken cancellationToken = default);
}
