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
        return (isUserData ? _user : _shared).GetOrSetAsync<T>(key, (_, token) => factory(token), default, CachePolicies.For(policy), tags, cancellationToken);
    }

    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default) =>
        (IsUserTag(tag) ? _user : _shared).RemoveByTagAsync(tag, token: cancellationToken);

    private static bool IsUserTag(string tag) => tag.StartsWith(CacheTags.UserPrefix, StringComparison.Ordinal);
}
