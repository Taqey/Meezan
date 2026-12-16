using Meezan.Domain.Entities;

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

/// <summary>Read-only view over past fund sync runs.</summary>
public interface IFundSyncRunHistory
{
    Task<FundSyncLog?> GetLatestRunAsync(CancellationToken cancellationToken = default);
    Task<(List<FundSyncLog> Items, int TotalCount)> GetRunHistoryAsync(int page, int pageSize, CancellationToken cancellationToken = default);
}
