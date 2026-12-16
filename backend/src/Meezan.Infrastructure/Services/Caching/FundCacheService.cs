using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Queries.Funds;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Features.Funds.Classification.Dtos;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Types.Dtos;
using Meezan.Domain.Entities;
using Meezan.Domain.Models;
using Meezan.Domain.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Meezan.Infrastructure.Services.Caching;

public partial class FundCacheService : IFundCacheService
{
    private const string CacheSchemaVersion = "v1";
    private readonly IServiceProvider _services;
    private readonly IMemoryCache _memoryCache;
    private readonly IConnectionMultiplexer? _redis;
    private readonly RedisOptions _options;
    private readonly ILogger<FundCacheService> _logger;
    private readonly string _prefix;

    // Concurrency flight guards
    private readonly SemaphoreSlim _classificationLock = new(1, 1);
    private readonly SemaphoreSlim _staticFundsLock = new(1, 1);
    private readonly SemaphoreSlim _pricesSnapshotLock = new(1, 1);

    // Metrics counters
    private long _l1Hits;
    private long _l1Misses;
    private long _l2Hits;
    private long _l2Misses;
    private DateTime? _lastRebuildUtc;

    // Circuit breaker state
    private DateTime? _circuitBreakerUntilUtc;
    private DateTime? _lastRedisErrorLoggedUtc;

    private long _fallbackCatalogVersion = 1;
    private long _fallbackPricesVersion = 1;

    public FundCacheService(
        IServiceProvider services,
        IMemoryCache memoryCache,
        IOptions<RedisOptions> options,
        IConfiguration configuration,
        ILogger<FundCacheService> logger,
        IConnectionMultiplexer? redis = null)
    {
        _services = services;
        _memoryCache = memoryCache;
        _options = options.Value;
        _logger = logger;
        _redis = redis;

        if (!string.IsNullOrWhiteSpace(_options.KeyPrefix))
        {
            _prefix = _options.KeyPrefix.TrimEnd(':');
        }
        else
        {
            var connStr = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(connStr))).Substring(0, 12).ToLowerInvariant();
            _prefix = $"meezan:{hash}";
        }

        SubscribePubSub();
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
                    _memoryCache.Remove($"{_prefix}:L1:classification");
                    _memoryCache.Remove($"{_prefix}:L1:static_funds");
                    _memoryCache.Remove($"{_prefix}:L1:catalog_ver");
                }
                if (msgStr.Contains("prices"))
                {
                    _memoryCache.Remove($"{_prefix}:L1:prices_snapshot");
                    _memoryCache.Remove($"{_prefix}:L1:prices_ver");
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

    private async Task<long> GetDatasetVersionAsync(string dataset, CancellationToken ct)
    {
        var l1VerKey = $"{_prefix}:L1:{dataset}_ver";
        if (_memoryCache.TryGetValue<long>(l1VerKey, out var l1Ver))
        {
            return l1Ver;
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
                    _memoryCache.Set(l1VerKey, v, TimeSpan.FromSeconds(15));
                    return v;
                }
                else
                {
                    await db.StringSetAsync(key, 1, TimeSpan.FromDays(30));
                    _memoryCache.Set(l1VerKey, 1L, TimeSpan.FromSeconds(15));
                    return 1;
                }
            }
            catch (Exception ex)
            {
                RecordRedisFailure(ex);
            }
        }

        var fallbackVer = dataset == "prices" ? _fallbackPricesVersion : _fallbackCatalogVersion;
        _memoryCache.Set(l1VerKey, fallbackVer, TimeSpan.FromSeconds(15));
        return fallbackVer;
    }

    private string BuildKey(string dataset, long version)
    {
        return $"{_prefix}:{CacheSchemaVersion}:{dataset}:v{version}";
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
}
