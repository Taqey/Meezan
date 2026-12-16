using Meezan.Application.Features.Funds.Sync.Dtos;
using Meezan.Domain.Entities;

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

/// <summary>Catalog sync: pulls the fund catalog and detects newly listed funds.</summary>
public interface IFundCatalogSyncService
{
    Task<FundSyncLog> RunSyncAsync(string triggeredBy, CancellationToken cancellationToken = default);
    Task<CheckNewFundsResultDto> CheckNewFundsAsync(string triggeredBy, CancellationToken cancellationToken = default);
}
