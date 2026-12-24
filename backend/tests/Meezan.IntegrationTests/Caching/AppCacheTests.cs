using Meezan.Application.Common.Interfaces.Caching;
using Meezan.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Meezan.IntegrationTests.Caching;

/// <summary>Memory only, as on a machine without Redis.</summary>
public sealed class AppCacheTests : IDisposable
{
    private readonly IHost _host = StorageHost.Build();
    private readonly Dictionary<string, int> _loads = [];

    private IAppCache Cache => _host.Services.GetRequiredService<IAppCache>();

    [Fact]
    public async Task A_hundred_misses_at_once_run_the_factory_once()
    {
        var runs = 0;
        var values = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Cache.GetOrCreateAsync("list", CachePolicy.Market, [CacheTags.Stocks], async token =>
        {
            Interlocked.Increment(ref runs);
            await Task.Delay(200, token);
            return 7;
        }).AsTask()));

        Assert.Equal(1, runs);
        Assert.All(values, value => Assert.Equal(7, value));
    }

    [Fact]
    public async Task Changing_one_stock_evicts_it_and_the_list_and_nothing_else()
    {
        await LoadAllAsync();

        await Cache.RemoveByTagAsync(CacheTags.Stock("abuk"));
        await Cache.RemoveByTagAsync(CacheTags.Stocks);
        await LoadAllAsync();

        Assert.Equal(new Dictionary<string, int> { ["ABUK"] = 2, ["COMI"] = 1, ["list"] = 2, ["PHF"] = 1, ["me"] = 1 }, _loads);
    }

    [Fact]
    public async Task Evicting_a_user_leaves_other_users_and_the_market()
    {
        await LoadAllAsync();
        await LoadAsync("you", CachePolicy.User, CacheTags.User("2"));

        await Cache.RemoveByTagAsync(CacheTags.User("1"));
        await LoadAllAsync();
        await LoadAsync("you", CachePolicy.User, CacheTags.User("2"));

        Assert.Equal(new Dictionary<string, int> { ["ABUK"] = 1, ["COMI"] = 1, ["list"] = 1, ["PHF"] = 1, ["me"] = 2, ["you"] = 1 }, _loads);
    }

    [Fact]
    public async Task User_data_cannot_be_cached_with_a_shared_policy() =>
        await Assert.ThrowsAsync<ArgumentException>(async () => await Cache.GetOrCreateAsync("x", CachePolicy.Detail, [CacheTags.User("1")], _ => Task.FromResult(1)));

    [Theory]
    [InlineData(CachePolicy.Detail)]
    [InlineData(CachePolicy.User)]
    public async Task An_eviction_that_meets_the_first_read_of_its_tag_is_not_lost(CachePolicy policy)
    {
        var lost = 0;
        for (var i = 0; i < 300; i++)
        {
            var (key, tag) = ($"race:{policy}:{i}", policy == CachePolicy.User ? CacheTags.User($"race{i}") : CacheTags.Stock($"RACE{i}"));
            await Cache.GetOrCreateAsync(key, policy, [tag], _ => Task.FromResult(1));

            await Task.WhenAll(
                Task.Run(async () => await Cache.RemoveByTagAsync(tag)),
                Task.Run(async () => await Cache.GetOrCreateAsync(key, policy, [tag], _ => Task.FromResult(2))),
                Task.Run(async () => await Cache.GetOrCreateAsync(key, policy, [tag], _ => Task.FromResult(2))));

            if (await Cache.GetOrCreateAsync(key, policy, [tag], _ => Task.FromResult(2)) == 1) lost++;
        }

        Assert.Equal(0, lost);
    }

    public void Dispose() => _host.Dispose();

    private async Task LoadAllAsync()
    {
        await LoadAsync("ABUK", CachePolicy.Detail, CacheTags.Stock("ABUK"));
        await LoadAsync("COMI", CachePolicy.Detail, CacheTags.Stock("COMI"));
        await LoadAsync("list", CachePolicy.Market, CacheTags.Stocks);
        await LoadAsync("PHF", CachePolicy.Detail, CacheTags.Fund("PHF"));
        await LoadAsync("me", CachePolicy.User, CacheTags.User("1"));
    }

    private async Task LoadAsync(string key, CachePolicy policy, string tag) =>
        await Cache.GetOrCreateAsync(key, policy, [tag], _ => Task.FromResult(_loads[key] = _loads.GetValueOrDefault(key) + 1));
}
