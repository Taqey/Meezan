using Meezan.Application.Common.Models;
using Meezan.Application.Features.AuditLogs.Queries.GetAudit;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IAuditReadService
{
    /// <summary>Changes across all entities or one kind of row, newest first.</summary>
    Task<PageDto<AdminAuditDto>> GetAsync(
        string? entity = null,
        string? entityId = null,
        string? action = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}
