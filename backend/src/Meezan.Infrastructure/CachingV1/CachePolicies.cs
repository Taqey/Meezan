using Meezan.Application.Common.Interfaces.Caching.V1;
using ZiggyCreatures.Caching.Fusion;

namespace Meezan.Infrastructure.CachingV1;

/// <summary>The durations of plan 4.5, in one place.</summary>
internal static class CachePolicies
{
    private static readonly FusionCacheEntryOptions Market = Shared(TimeSpan.FromMinutes(5), TimeSpan.FromHours(12));
    private static readonly FusionCacheEntryOptions History = Shared(TimeSpan.FromMinutes(30), TimeSpan.FromHours(24));
    private static readonly FusionCacheEntryOptions Reference = Shared(TimeSpan.FromHours(1), TimeSpan.FromDays(7));
    private static readonly FusionCacheEntryOptions User = new(TimeSpan.FromMinutes(1));

    /// <summary>Only in this process: every server looks up its own markers.</summary>
    public static readonly FusionCacheEntryOptions Marker = new FusionCacheEntryOptions(TimeSpan.FromHours(1)).SetSkipDistributedCache(true, true);

    public static FusionCacheEntryOptions For(CachePolicy policy) => policy switch
    {
        CachePolicy.Market or CachePolicy.Detail => Market,
        CachePolicy.History => History,
        CachePolicy.Reference => Reference,
        CachePolicy.User => User,
        _ => throw new ArgumentOutOfRangeException(nameof(policy))
    };

    /// <summary>A rendered response. Never served stale: the next request simply renders it again.</summary>
    public static FusionCacheEntryOptions Response(TimeSpan duration) => WithRedisLimits(new FusionCacheEntryOptions(duration));

    /// <summary>Fail-safe: when SQL fails, the last known answer is served for a while instead of an error.</summary>
    private static FusionCacheEntryOptions Shared(TimeSpan memory, TimeSpan redis) =>
        WithRedisLimits(new FusionCacheEntryOptions(memory)
            .SetDistributedCacheDuration(redis)
            .SetFailSafe(true, redis, TimeSpan.FromSeconds(30)));

    private static FusionCacheEntryOptions WithRedisLimits(FusionCacheEntryOptions options)
    {
        options.DistributedCacheSoftTimeout = TimeSpan.FromMilliseconds(300);
        options.DistributedCacheHardTimeout = TimeSpan.FromSeconds(1);
        options.AllowBackgroundDistributedCacheOperations = true;
        options.AllowBackgroundBackplaneOperations = true;
        return options;
    }
}
