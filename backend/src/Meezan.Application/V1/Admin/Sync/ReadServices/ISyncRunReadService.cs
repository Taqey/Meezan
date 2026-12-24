using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Sync.ReadServices;

/// <summary>The log of what every refresh did, kept 90 days.</summary>
public interface ISyncRunReadService
{
    /// <summary>Newest first.</summary>
    Task<PageDto<SyncRunDto>> GetAsync(string? source, int page, int pageSize, CancellationToken cancellationToken = default);
}
