using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

/// <summary>Price sync: scheduled/manual price runs and per-fund price backfills.</summary>
public interface IFundPriceSyncService
{
    Task<FundPriceSyncResultDto> RunPriceSyncAsync(string triggeredBy, CancellationToken cancellationToken = default);
    Task<FundPriceHistoryBackfillResultDto> BackfillPriceHistoryAsync(bool dryRun = true, int? specificFundId = null, CancellationToken cancellationToken = default);
    Task<FetchFundMissingPricesResultDto> FetchMissingPricesForFundAsync(int fundId, string triggeredBy, bool bypassCooldown = false, CancellationToken cancellationToken = default);
}
