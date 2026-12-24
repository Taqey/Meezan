using Meezan.Application.Common.Interfaces.Caching;
using Meezan.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StackExchange.Redis;

namespace Meezan.IntegrationTests.Caching;

/// <summary>Two hosts stand for two servers. The Redis-compatible server is really stopped and started.</summary>
public sealed class RedisCacheTests : IDisposable
{
    private readonly RedisServer _redis = new();
    private readonly IHost _first = StorageHost.Build(TestDatabases.Redis);
    private readonly IHost _second = StorageHost.Build(TestDatabases.Redis);

    [Fact]
    public async Task Servers_share_market_data_and_evictions_but_never_user_data()
    {
        await _redis.StartAsync();

        await Eventually.TrueAsync(SharesAsync, "the second server reads what the first cached");
        await Eventually.TrueAsync(EvictsEverywhereAsync, "an eviction on one server reaches the other");

        await GetAsync(_first, "secret-balance", 5, CachePolicy.User, CacheTags.User("u1"));
        await Task.Delay(500);
        await using var admin = await ConnectionMultiplexer.ConnectAsync(TestDatabases.Redis);
        var keys = admin.GetServer(TestDatabases.Redis).Keys(pattern: "*").Select(x => x.ToString()).ToList();
        Assert.NotEmpty(keys);
        Assert.DoesNotContain(keys, key => key.Contains("secret-balance") || key.Contains("u1"));
        Assert.Equal(6, await GetAsync(_second, "secret-balance", 6, CachePolicy.User, CacheTags.User("u1")));
    }

    [Fact]
    public async Task Redis_down_at_startup_and_again_later_only_costs_speed()
    {
        Assert.Equal(1, await GetAsync(_first, "a", 1));
        Assert.Equal(1, await GetAsync(_first, "a", 2));
        Assert.Equal(1, await GetAsync(_second, "warm", 1));

        // Longer than the library's own subscribe retries.
        await Task.Delay(TimeSpan.FromSeconds(12));
        await _redis.StartAsync();
        await Eventually.TrueAsync(SharesAsync, "sharing starts by itself after Redis comes up", 40);
        await Eventually.TrueAsync(EvictsEverywhereAsync, "evictions travel after Redis comes up", 40);

        _redis.Stop();
        Assert.Equal(9, await GetAsync(_first, "while-down", 9));
        Assert.Equal(9, await GetAsync(_first, "while-down", 10));

        await _redis.StartAsync();
        await Eventually.TrueAsync(SharesAsync, "sharing comes back after an outage", 40);
        await Eventually.TrueAsync(EvictsEverywhereAsync, "evictions travel again after an outage", 40);
    }

    public void Dispose()
    {
        _first.Dispose();
        _second.Dispose();
        _redis.Dispose();
    }

    private async Task<bool> SharesAsync()
    {
        var key = Guid.NewGuid().ToString();
        await GetAsync(_first, key, 1);
        await Task.Delay(200);
        return await GetAsync(_second, key, 2) == 1;
    }

    private async Task<bool> EvictsEverywhereAsync()
    {
        var (key, tag) = (Guid.NewGuid().ToString(), CacheTags.Stock(Guid.NewGuid().ToString()));
        await GetAsync(_first, key, 1, CachePolicy.Detail, tag);
        await Task.Delay(200);
        if (await GetAsync(_second, key, 2, CachePolicy.Detail, tag) != 1) return false;
        await _first.Services.GetRequiredService<IAppCache>().RemoveByTagAsync(tag);
        await Task.Delay(300);
        return await GetAsync(_second, key, 3, CachePolicy.Detail, tag) == 3;
    }

    private static async Task<int> GetAsync(IHost host, string key, int value, CachePolicy policy = CachePolicy.Market, string tag = CacheTags.Stocks) =>
        await host.Services.GetRequiredService<IAppCache>().GetOrCreateAsync(key, policy, [tag], _ => Task.FromResult(value));
}
