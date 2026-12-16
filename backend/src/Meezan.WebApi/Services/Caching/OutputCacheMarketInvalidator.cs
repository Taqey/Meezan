using Meezan.Application.Common.Interfaces.Caching;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Services.Caching;

/// <summary>
/// Evicts the pre-compressed OutputCache "market" tag whenever market data changes.
/// </summary>
public sealed class OutputCacheMarketInvalidator : IMarketCacheInvalidator
{
    private readonly IOutputCacheStore _outputCache;
    private readonly ILogger<OutputCacheMarketInvalidator> _logger;

    public OutputCacheMarketInvalidator(
        IOutputCacheStore outputCache,
        ILogger<OutputCacheMarketInvalidator> logger)
    {
        _outputCache = outputCache;
        _logger = logger;
    }

    public async ValueTask InvalidateMarketAsync(CancellationToken ct = default)
    {
        await _outputCache.EvictByTagAsync(WebApiPerformanceExtensions.MarketCacheTag, ct);
        _logger.LogInformation("Event-driven market OutputCache evicted (tag={Tag}).", WebApiPerformanceExtensions.MarketCacheTag);
    }
}
