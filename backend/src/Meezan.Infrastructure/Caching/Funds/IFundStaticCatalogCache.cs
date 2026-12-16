using Meezan.Application.Common.Models.Caching;

namespace Meezan.Infrastructure.Caching;

public interface IFundStaticCatalogCache
{
    Task<Dictionary<int, CachedFundStatic>> GetAsync(CancellationToken ct = default);
}
