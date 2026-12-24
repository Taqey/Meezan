using Meezan.Application.Common.Interfaces.Caching.V1;
using ZiggyCreatures.Caching.Fusion;

namespace Meezan.Infrastructure.CachingV1;

/// <summary>Two separate caches: one shared through Redis, and one for users' data that has no Redis at all.</summary>
internal sealed class AppCache(IFusionCacheProvider caches) : IAppCache
{
    public const string SharedName = "meezan-shared";
    public const string UserName = "meezan-user";

    private readonly IFusionCache _shared = caches.GetCache(SharedName);
    private readonly IFusionCache _user = caches.GetCache(UserName);

    public ValueTask<T> GetOrCreateAsync<T>(string key, CachePolicy policy, IReadOnlyCollection<string> tags, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken = default)
    {
        var isUserData = policy == CachePolicy.User;
        if (!isUserData && tags.Any(IsUserTag)) throw new ArgumentException("Data tagged with a user needs the User policy.", nameof(policy));
        var cache = isUserData ? _user : _shared;
        return cache.GetOrSetAsync<T>(key, async (_, token) =>
        {
            await LoadMarkersAsync(cache, tags, token);
            return await factory(token);
        }, default, CachePolicies.For(policy), tags, cancellationToken);
    }

    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default) =>
        (IsUserTag(tag) ? _user : _shared).RemoveByTagAsync(tag, token: cancellationToken);

    /// <summary>
    /// FusionCache looks a tag's eviction time up on the first read that needs it. An eviction at that same moment can be
    /// overwritten and lost. Looking it up here, before the data is read, closes the gap: an eviction that is lost now
    /// belongs to a write that the data read below already sees.
    /// </summary>
    private static async Task LoadMarkersAsync(IFusionCache cache, IReadOnlyCollection<string> tags, CancellationToken cancellationToken)
    {
        foreach (var tag in tags)
        {
            var probe = "marker:" + tag;
            if ((await cache.TryGetAsync<bool>(probe, CachePolicies.Marker, cancellationToken)).HasValue) continue;
            await cache.SetAsync(probe, true, CachePolicies.Marker, [tag], cancellationToken);
            await cache.TryGetAsync<bool>(probe, CachePolicies.Marker, cancellationToken);
        }
    }

    private static bool IsUserTag(string tag) => tag.StartsWith(CacheTags.UserPrefix, StringComparison.Ordinal);
}
