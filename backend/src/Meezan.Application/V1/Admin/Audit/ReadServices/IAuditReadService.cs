using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Audit.ReadServices;

public interface IAuditReadService
{
    /// <summary>Changes of one kind of row, newest first; of one row when an id is given.</summary>
    Task<PageDto<AdminAuditDto>> GetAsync(string entity, string? entityId, int page, int pageSize, CancellationToken cancellationToken = default);
}
