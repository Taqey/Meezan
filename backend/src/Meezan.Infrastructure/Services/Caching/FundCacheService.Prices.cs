using System.Text.Json;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Meezan.Infrastructure.Services.Caching;

public partial class FundCacheService
{
    public async Task<Dictionary<int, CachedFundPriceSnapshot>> GetPricesSnapshotAsync(CancellationToken ct = default)
    {
        var ver = await GetDatasetVersionAsync("prices", ct);
        var l1Key = $"{_prefix}:L1:prices_snapshot:v{ver}";

        if (_memoryCache.TryGetValue<Dictionary<int, CachedFundPriceSnapshot>>(l1Key, out var l1Val))
        {
            Interlocked.Increment(ref _l1Hits);
            return l1Val!;
        }

        Interlocked.Increment(ref _l1Misses);

        var l2Key = BuildKey("prices_snapshot", ver);
        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var raw = await db.StringGetAsync(l2Key);
                if (raw.HasValue)
                {
                    Interlocked.Increment(ref _l2Hits);
                    var cached = JsonSerializer.Deserialize<Dictionary<int, CachedFundPriceSnapshot>>(raw.ToString());
                    if (cached != null)
                    {
                        _memoryCache.Set(l1Key, cached, TimeSpan.FromMinutes(10));
                        return cached;
                    }
                }
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        Interlocked.Increment(ref _l2Misses);

        await _pricesSnapshotLock.WaitAsync(ct);
        try
        {
            if (_memoryCache.TryGetValue<Dictionary<int, CachedFundPriceSnapshot>>(l1Key, out var recheck))
            {
                return recheck!;
            }

            var rebuilt = await RebuildPricesSnapshotAsync(ct);
            _memoryCache.Set(l1Key, rebuilt, TimeSpan.FromMinutes(10));

            if (IsRedisAvailable())
            {
                try
                {
                    var db = _redis!.GetDatabase();
                    var json = JsonSerializer.Serialize(rebuilt);
                    await db.StringSetAsync(l2Key, json, TimeSpan.FromDays(7));
                }
                catch (Exception ex)
                {
                    RecordRedisFailure(ex);
                }
            }

            return rebuilt;
        }
        finally
        {
            _pricesSnapshotLock.Release();
        }
    }

    private async Task<Dictionary<int, CachedFundPriceSnapshot>> RebuildPricesSnapshotAsync(CancellationToken ct)
    {
        using var scope = _services.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var funds = await fundRepo.GetAllAsync(ct);

        return funds.ToDictionary(f => f.Id, f => new CachedFundPriceSnapshot
        {
            FundId = f.Id,
            CurrentPrice = f.CurrentPrice,
            DailyChange = f.DailyChange,
            Return1M = f.Return1M,
            Return3M = f.Return3M,
            Return6M = f.Return6M,
            Return1Y = f.Return1Y,
            Return3Y = f.Return3Y,
            PricesUpdatedAt = f.PricesUpdatedAt
        });
    }

    public async Task<List<CachedPricePoint>> GetPriceHistoryAsync(int fundId, CancellationToken ct = default)
    {
        var ver = await GetDatasetVersionAsync("prices", ct);
        var l1Key = $"{_prefix}:L1:price_history:{fundId}:v{ver}";

        if (_memoryCache.TryGetValue<List<CachedPricePoint>>(l1Key, out var l1Val))
        {
            Interlocked.Increment(ref _l1Hits);
            return l1Val!;
        }

        var l2Key = $"{_prefix}:{CacheSchemaVersion}:price_history:{fundId}:v{ver}";
        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var raw = await db.StringGetAsync(l2Key);
                if (raw.HasValue)
                {
                    Interlocked.Increment(ref _l2Hits);
                    var cached = JsonSerializer.Deserialize<List<CachedPricePoint>>(raw.ToString());
                    if (cached != null)
                    {
                        _memoryCache.Set(l1Key, cached, TimeSpan.FromMinutes(10));
                        return cached;
                    }
                }
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        using var scope = _services.CreateScope();
        var repo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var points = await repo.GetByFundIdAsync(fundId, ct);
        var dtos = points.Select(p => new CachedPricePoint
        {
            Date = p.Date,
            Price = p.Price,
            Change = p.Change,
            Performance = p.Performance
        }).ToList();

        _memoryCache.Set(l1Key, dtos, TimeSpan.FromMinutes(10));

        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var json = JsonSerializer.Serialize(dtos);
                await db.StringSetAsync(l2Key, json, TimeSpan.FromDays(7));
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        return dtos;
    }

    public async Task InvalidateCatalogAsync(CancellationToken ct = default)
    {
        Interlocked.Increment(ref _fallbackCatalogVersion);
        _memoryCache.Remove($"{_prefix}:L1:catalog_ver");

        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var key = $"{_prefix}:{CacheSchemaVersion}:version:catalog";
                await db.StringIncrementAsync(key);

                var sub = _redis.GetSubscriber();
                await sub.PublishAsync(RedisChannel.Literal($"{_prefix}:pubsub:invalidation"), "catalog");
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        _ = Task.Run(async () =>
        {
            try
            {
                await GetClassificationDatasetAsync(CancellationToken.None);
                await GetStaticFundsAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Background warm up after catalog invalidation failed");
            }
        });
    }

    public async Task InvalidatePricesAsync(CancellationToken ct = default)
    {
        Interlocked.Increment(ref _fallbackPricesVersion);
        _memoryCache.Remove($"{_prefix}:L1:prices_ver");

        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var key = $"{_prefix}:{CacheSchemaVersion}:version:prices";
                await db.StringIncrementAsync(key);

                var sub = _redis.GetSubscriber();
                await sub.PublishAsync(RedisChannel.Literal($"{_prefix}:pubsub:invalidation"), "prices");
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        _ = Task.Run(async () =>
        {
            try
            {
                await GetPricesSnapshotAsync(CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Background warm up after prices invalidation failed");
            }
        });
    }

    public async Task ClearFundCacheAsync(CancellationToken ct = default)
    {
        if (IsRedisAvailable())
        {
            try
            {
                var endpoint = _redis!.GetEndPoints().FirstOrDefault();
                if (endpoint != null)
                {
                    var server = _redis.GetServer(endpoint);
                    var keys = server.Keys(pattern: $"{_prefix}:*").ToArray();
                    if (keys.Length > 0)
                    {
                        var db = _redis.GetDatabase();
                        await db.KeyDeleteAsync(keys);
                    }
                }
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        await InvalidateCatalogAsync(ct);
        await InvalidatePricesAsync(ct);
    }

    public async Task RebuildAllAsync(CancellationToken ct = default)
    {
        await InvalidateCatalogAsync(ct);
        await InvalidatePricesAsync(ct);
        await GetClassificationDatasetAsync(ct);
        await GetStaticFundsAsync(ct);
        await GetPricesSnapshotAsync(ct);
    }
}
