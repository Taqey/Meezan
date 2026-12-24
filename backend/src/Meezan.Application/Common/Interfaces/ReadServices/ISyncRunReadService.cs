using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Queries.GetSyncRuns;

namespace Meezan.Application.Common.Interfaces.ReadServices;

/// <summary>The log of what every refresh did, kept 90 days.</summary>
public interface ISyncRunReadService
{
    /// <summary>Newest first.</summary>
    Task<PageDto<SyncRunDto>> GetAsync(string? source, int page, int pageSize, CancellationToken cancellationToken = default);
}
