using Meezan.Application.Common.Models.Caching;

namespace Meezan.Infrastructure.Caching;

public interface IFundClassificationCache
{
    Task<CachedClassificationDataset> GetAsync(CancellationToken ct = default);
}
