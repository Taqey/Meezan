using Meezan.Application.Common.Models.Caching;

namespace Meezan.Infrastructure.Caching;

public interface IFundPricesCache
{
    Task<Dictionary<int, CachedFundPriceSnapshot>> GetSnapshotAsync(CancellationToken ct = default);
    Task<List<CachedPricePoint>> GetHistoryAsync(int fundId, CancellationToken ct = default);
}
