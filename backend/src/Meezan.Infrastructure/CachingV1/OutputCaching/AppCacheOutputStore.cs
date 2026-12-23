using Microsoft.AspNetCore.OutputCaching;
using ZiggyCreatures.Caching.Fusion;

namespace Meezan.Infrastructure.CachingV1.OutputCaching;

/// <summary>
/// Keeps rendered responses in the shared cache, so they get Redis, the backplane and recovery with it,
/// and one tag eviction clears both the data and the responses made from it.
/// </summary>
internal sealed class AppCacheOutputStore(IFusionCacheProvider caches) : IOutputCacheStore
{
    private const string Prefix = "response:";
    private readonly IFusionCache _cache = caches.GetCache(AppCache.SharedName);

    public ValueTask<byte[]?> GetAsync(string key, CancellationToken cancellationToken) =>
        _cache.GetOrDefaultAsync<byte[]>(Prefix + key, token: cancellationToken);

    public ValueTask SetAsync(string key, byte[] value, string[]? tags, TimeSpan validFor, CancellationToken cancellationToken) =>
        _cache.SetAsync(Prefix + key, value, CachePolicies.Response(validFor), tags, cancellationToken);

    public ValueTask EvictByTagAsync(string tag, CancellationToken cancellationToken) => _cache.RemoveByTagAsync(tag, token: cancellationToken);
}
