using Meezan.Application.Common.Interfaces.Caching;

namespace Meezan.Infrastructure.Caching;

public class NoOpFundPriceCacheInvalidator : IFundPriceCacheInvalidator
{
    public Task InvalidatePriceCacheAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task InvalidateAllFundCachesAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}
