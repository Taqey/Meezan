namespace Meezan.Application.Common.Interfaces.Caching;

/// <summary>
/// Event-driven market cache invalidation contract.
/// Evicts cached market responses immediately when background scrapes or admin edits change data.
/// </summary>
public interface IMarketCacheInvalidator
{
    ValueTask InvalidateMarketAsync(CancellationToken ct = default);
}
