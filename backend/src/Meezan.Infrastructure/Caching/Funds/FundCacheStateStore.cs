using System.Security.Cryptography;
using System.Text;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// Manages fund cache versioning, FusionCache L1/L2 access, Redis pub/sub invalidation, and metrics.
/// </summary>
public sealed class FundCacheStateStore : IFundCacheStateStore
{
    private const string CacheSchemaVersion = "v1";

    private readonly IMarketCacheService _cache;
    private readonly IConnectionMultiplexer? _redis;
    private readonly ILogger<FundCacheStateStore> _logger;
    private readonly string _prefix;

    private long _l1Hits = 0;
    private long _l1Misses = 0;
    private long _l2Hits = 0;
    private long _l2Misses = 0;
    private DateTime? _lastRebuildUtc;
    private DateTime? _circuitBreakerUntilUtc;
    private DateTime? _lastRedisErrorLoggedUtc;
    private long _fallbackCatalogVersion = 1;
    private long _fallbackPricesVersion = 1;

    public FundCacheStateStore(
        IMarketCacheService cache,
        IOptions<RedisOptions> options,
        IConfiguration configuration,
        ILogger<FundCacheStateStore> logger,
        IConnectionMultiplexer? redis = null)
    {
        _cache = cache;
        _redis = redis;
        _logger = logger;

        var keyPrefix = options.Value.KeyPrefix;
        if (!string.IsNullOrWhiteSpace(keyPrefix))
        {
            _prefix = keyPrefix.TrimEnd(':');
        }
        else
        {
            var connStr = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(connStr)))[..12].ToLowerInvariant();
            _prefix = $"meezan:{hash}";
        }

        SubscribePubSub();
    }

    public string Prefix => _prefix;

    public string BuildVersionedKey(string dataset, long version) =>
        $"{_prefix}:{CacheSchemaVersion}:{dataset}:v{version}";

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default) =>
        _cache.GetAsync<T>(key, ct);

    public Task SetAsync<T>(string key, T value, TimeSpan l1Ttl, CancellationToken ct = default) =>
        _cache.SetAsync(key, value, l1Ttl, ct);

    public Task RemoveAsync(string key, CancellationToken ct = default) =>
        _cache.RemoveAsync(key, ct);

    public void RecordL1Hit() => Interlocked.Increment(ref _l1Hits);
    public void RecordL1Miss() => Interlocked.Increment(ref _l1Misses);
    public void RecordL2Miss() => Interlocked.Increment(ref _l2Misses);
    public void RecordRebuild() => _lastRebuildUtc = DateTime.UtcNow;

    public async Task<long> GetDatasetVersionAsync(string dataset, CancellationToken ct = default)
    {
        var verCacheKey = $"{_prefix}:ver:{dataset}";
        var cachedVer = await _cache.GetAsync<long?>(verCacheKey, ct);
        if (cachedVer.HasValue && cachedVer.Value > 0)
        {
            return cachedVer.Value;
        }

        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var key = $"{_prefix}:{CacheSchemaVersion}:version:{dataset}";
                var val = await db.StringGetAsync(key);
                if (val.HasValue && long.TryParse((string?)val, out var v))
                {
                    await _cache.SetAsync(verCacheKey, (long?)v, TimeSpan.FromSeconds(15), ct);
                    return v;
                }

                await db.StringSetAsync(key, 1, TimeSpan.FromDays(30));
                await _cache.SetAsync(verCacheKey, (long?)1L, TimeSpan.FromSeconds(15), ct);
                return 1;
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        var fallbackVer = dataset == "prices"
            ? Interlocked.Read(ref _fallbackPricesVersion)
            : Interlocked.Read(ref _fallbackCatalogVersion);
        await _cache.SetAsync(verCacheKey, (long?)fallbackVer, TimeSpan.FromSeconds(15), ct);
        return fallbackVer;
    }

    public async Task BumpVersionAsync(string dataset, CancellationToken ct = default)
    {
        if (dataset == "prices")
            Interlocked.Increment(ref _fallbackPricesVersion);
        else
            Interlocked.Increment(ref _fallbackCatalogVersion);

        await _cache.RemoveAsync($"{_prefix}:ver:{dataset}", ct);

        if (IsRedisAvailable())
        {
            try
            {
                var db = _redis!.GetDatabase();
                var key = $"{_prefix}:{CacheSchemaVersion}:version:{dataset}";
                await db.StringIncrementAsync(key);
                var sub = _redis.GetSubscriber();
                await sub.PublishAsync(RedisChannel.Literal($"{_prefix}:pubsub:invalidation"), dataset);
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }
    }

    public async Task ClearAllAsync(CancellationToken ct = default)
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
                        await _redis.GetDatabase().KeyDeleteAsync(keys);
                    }
                }
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }
    }

    public async Task<CacheStatusDto> GetStatusAsync(CancellationToken ct = default)
    {
        bool connected = IsRedisAvailable();
        long catalogVer = await GetDatasetVersionAsync("catalog", ct);
        long pricesVer = await GetDatasetVersionAsync("prices", ct);
        int keyCount = 0;
        long approxBytes = 0;

        if (connected)
        {
            try
            {
                var endpoint = _redis!.GetEndPoints().FirstOrDefault();
                if (endpoint != null)
                {
                    var server = _redis.GetServer(endpoint);
                    var keys = server.Keys(pattern: $"{_prefix}:*").ToArray();
                    keyCount = keys.Length;
                    approxBytes = keyCount * 1536L;
                }
            }
            catch
            {
            }
        }

        return new CacheStatusDto(
            RedisConnected: connected,
            CatalogVersion: catalogVer,
            PricesVersion: pricesVer,
            KeyCount: keyCount,
            ApproximateSizeBytes: approxBytes,
            L1Hits: Interlocked.Read(ref _l1Hits),
            L1Misses: Interlocked.Read(ref _l1Misses),
            L2Hits: Interlocked.Read(ref _l2Hits),
            L2Misses: Interlocked.Read(ref _l2Misses),
            LastRebuildUtc: _lastRebuildUtc,
            KeyPrefix: _prefix);
    }

    private void SubscribePubSub()
    {
        if (_redis == null || !_redis.IsConnected) return;

        try
        {
            var sub = _redis.GetSubscriber();
            sub.Subscribe(RedisChannel.Literal($"{_prefix}:pubsub:invalidation"), (channel, message) =>
            {
                var msgStr = message.ToString();
                if (msgStr.Contains("catalog"))
                {
                    _ = _cache.RemoveAsync($"{_prefix}:ver:catalog");
                }
                if (msgStr.Contains("prices"))
                {
                    _ = _cache.RemoveAsync($"{_prefix}:ver:prices");
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to subscribe to Redis invalidation pubsub channel");
        }
    }

    private bool IsRedisAvailable()
    {
        if (_redis == null || !_redis.IsConnected) return false;
        if (_circuitBreakerUntilUtc.HasValue && DateTime.UtcNow < _circuitBreakerUntilUtc.Value) return false;
        return true;
    }

    private void RecordRedisFailure(Exception ex)
    {
        _circuitBreakerUntilUtc = DateTime.UtcNow.AddSeconds(30);
        var now = DateTime.UtcNow;
        if (!_lastRedisErrorLoggedUtc.HasValue || now - _lastRedisErrorLoggedUtc.Value > TimeSpan.FromSeconds(30))
        {
            _lastRedisErrorLoggedUtc = now;
            _logger.LogError(ex, "Redis operation failed. Circuit breaker opened for 30s. Falling back to L1/SQL.");
        }
    }
}
