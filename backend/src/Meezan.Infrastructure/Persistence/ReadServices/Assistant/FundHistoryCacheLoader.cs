using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Persistence.ReadServices.Assistant;

public static class FundHistoryCacheLoader
{
    public static async Task<List<FundPriceHistory>> GetCachedHistoryAsync(
        IFundPriceHistoryRepository historyRepo,
        IMarketCacheService cache,
        int fundId,
        CancellationToken ct)
    {
        var cacheKey = $"assistant_fund_hist_{fundId}";
        return await cache.GetOrSetAsync(
            cacheKey,
            async token =>
            {
                var list = await historyRepo.GetByFundIdAsync(fundId, token);
                return list.Where(h => h.Price > 0).OrderBy(h => h.Date).ToList();
            },
            TimeSpan.FromMinutes(15),
            TimeSpan.FromDays(7),
            ct);
    }
}
