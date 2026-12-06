using System.Diagnostics;
using Meezan.Infrastructure.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using ZiggyCreatures.Caching.Fusion;

namespace Meezan.Infrastructure.Tests.Caching;

public class FusionCacheMarketServiceTests
{
    private static HybridRedisCacheService CreateMemoryBackedService()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Redis:Host"] = "",
                ["Redis:KeyPrefix"] = "meezan-test:",
            })
            .Build();
        var memory = new MemoryCache(new MemoryCacheOptions());
        return new HybridRedisCacheService(config, memory, NullLogger<HybridRedisCacheService>.Instance);
    }

    [Fact]
    public void DefaultEntryOptions_ShouldHaveTunedFailSafeAndEagerRefreshSettings()
    {
        var opts = HybridRedisCacheService.CreateDefaultEntryOptions();
        Assert.Equal(TimeSpan.FromMinutes(10), opts.Duration);
        Assert.True(opts.IsFailSafeEnabled);
        Assert.Equal(TimeSpan.FromHours(2), opts.FailSafeMaxDuration);
        Assert.Equal(TimeSpan.FromSeconds(30), opts.FailSafeThrottleDuration);
        Assert.Equal(0.8f, opts.EagerRefreshThreshold);
        Assert.Equal(TimeSpan.FromSeconds(5), opts.JitterMaxDuration);
        Assert.Equal(TimeSpan.FromMilliseconds(250), opts.FactorySoftTimeout);
        Assert.Equal(TimeSpan.FromSeconds(3), opts.FactoryHardTimeout);
        Assert.Equal(TimeSpan.FromMilliseconds(150), opts.DistributedCacheSoftTimeout);
        Assert.Equal(TimeSpan.FromSeconds(1.5), opts.DistributedCacheHardTimeout);
        Assert.True(opts.AllowBackgroundDistributedCacheOperations);
    }

    [Fact]
    public async Task SetGetRemove_AndL1Benchmark_ShouldCompleteUnder50MsFor1000Hits()
    {
        using var cache = CreateMemoryBackedService();
        Assert.Equal("FusionCache+Memory", cache.ProviderName);

        await cache.SetAsync("bench:key", "payload-value", TimeSpan.FromMinutes(5));
        var initial = await cache.GetAsync<string>("bench:key");
        Assert.Equal("payload-value", initial);

        var sw = Stopwatch.StartNew();
        for (var i = 0; i < 1000; i++)
        {
            var hit = await cache.GetAsync<string>("bench:key");
            Assert.Equal("payload-value", hit);
        }
        sw.Stop();
        Assert.True(sw.ElapsedMilliseconds < 50, $"Expected 1000 L1 hits < 50ms, got {sw.ElapsedMilliseconds}ms");

        await cache.RemoveAsync("bench:key");
        var removed = await cache.GetAsync<string>("bench:key");
        Assert.Null(removed);
    }

    [Fact]
    public async Task FailSafe_ShouldServeStaleValue_WhenFactoryThrowsAfterExpiration()
    {
        using var cache = CreateMemoryBackedService();
        var options = new FusionCacheEntryOptions(TimeSpan.FromMilliseconds(30))
        {
            IsFailSafeEnabled = true,
            FailSafeMaxDuration = TimeSpan.FromMinutes(5),
            FailSafeThrottleDuration = TimeSpan.FromSeconds(10),
        };

        var seeded = await cache.FusionCache.GetOrSetAsync<string>(
            "failsafe:key",
            _ => Task.FromResult("stale-but-valid"),
            options);
        Assert.Equal("stale-but-valid", seeded);

        await Task.Delay(80);

        var fallback = await cache.FusionCache.GetOrSetAsync<string>(
            "failsafe:key",
            _ => throw new InvalidOperationException("Simulated backend timeout"),
            options);
        Assert.Equal("stale-but-valid", fallback);
    }
}
