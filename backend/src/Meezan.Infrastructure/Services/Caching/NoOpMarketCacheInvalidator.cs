using Meezan.Application.Common.Interfaces.Caching;

namespace Meezan.Infrastructure.Services.Caching;

/// <summary>
/// Fallback no-op invalidator for headless workers or test hosts without ASP.NET Core OutputCache.
/// </summary>
public sealed class NoOpMarketCacheInvalidator : IMarketCacheInvalidator
{
    public ValueTask InvalidateMarketAsync(CancellationToken ct = default) => ValueTask.CompletedTask;
}
