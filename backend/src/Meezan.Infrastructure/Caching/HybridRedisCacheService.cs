using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Backplane.StackExchangeRedis;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// L1+L2 Hybrid Cache backed by ZiggyCreatures.FusionCache (Memory + optional Redis L2 & Backplane)
/// with Fail-Safe, EagerRefresh, Jitter, and Stampede Protection.
/// </summary>
public sealed class HybridRedisCacheService : IMarketCacheService, IDisposable
{
    private readonly IMemoryCache _memory;
    private readonly ILogger<HybridRedisCacheService> _logger;
    private readonly string _prefix;
    private readonly ConnectionMultiplexer? _muxer;
    private readonly FusionCache _fusion;

    public static FusionCacheEntryOptions CreateDefaultEntryOptions() => new()
    {
        Duration = TimeSpan.FromMinutes(10),
        DistributedCacheDuration = TimeSpan.FromDays(7),
        IsFailSafeEnabled = true,
        FailSafeMaxDuration = TimeSpan.FromHours(2),
        FailSafeThrottleDuration = TimeSpan.FromSeconds(30),
        EagerRefreshThreshold = 0.8f,
        JitterMaxDuration = TimeSpan.FromSeconds(5),
        FactorySoftTimeout = TimeSpan.FromMilliseconds(250),
        FactoryHardTimeout = TimeSpan.FromSeconds(3),
        DistributedCacheSoftTimeout = TimeSpan.FromMilliseconds(150),
        DistributedCacheHardTimeout = TimeSpan.FromSeconds(1.5),
        AllowBackgroundDistributedCacheOperations = true,
    };

    public HybridRedisCacheService(
        IConfiguration configuration,
        IMemoryCache memory,
        ILogger<HybridRedisCacheService> logger)
    {
        _memory = memory;
        _logger = logger;

        var section = configuration.GetSection("Redis");
        var host = section["Host"]?.Trim();
        var port = section.GetValue("Port", 6379);
        var user = section["User"]?.Trim();
        var password = section["Password"];
        var ssl = section.GetValue("Ssl", false);
        _prefix = section["KeyPrefix"] ?? "meezan:";

        if (!string.IsNullOrWhiteSpace(host))
        {
            try
            {
                var opts = new ConfigurationOptions
                {
                    AbortOnConnectFail = false,
                    ConnectTimeout = 3000,
                    SyncTimeout = 3000,
                    Ssl = ssl,
                };
                opts.EndPoints.Add(host, port);
                if (!string.IsNullOrWhiteSpace(user)) opts.User = user;
                if (!string.IsNullOrWhiteSpace(password)) opts.Password = password;
                _muxer = ConnectionMultiplexer.Connect(opts);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis connection failed during startup; falling back to FusionCache Memory-only.");
            }
        }

        var fusionOptions = new FusionCacheOptions
        {
            DefaultEntryOptions = CreateDefaultEntryOptions(),
            CacheKeyPrefix = _prefix,
        };
        _fusion = new FusionCache(Options.Create(fusionOptions), _memory);

        if (_muxer is { IsConnected: true })
        {
            try
            {
                var redisCache = new RedisCache(Options.Create(new RedisCacheOptions
                {
                    ConnectionMultiplexerFactory = () => Task.FromResult<IConnectionMultiplexer>(_muxer)
                }));
                var backplane = new RedisBackplane(Options.Create(new RedisBackplaneOptions
                {
                    ConnectionMultiplexerFactory = () => Task.FromResult<IConnectionMultiplexer>(_muxer)
                }));
                _fusion.SetupDistributedCache(redisCache, new FusionCacheSystemTextJsonSerializer());
                _fusion.SetupBackplane(backplane);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "FusionCache Redis L2/Backplane setup failed; continuing with L1 Memory.");
            }
        }
    }

    public IFusionCache FusionCache => _fusion;

    public string ProviderName => _muxer is { IsConnected: true } ? "FusionCache+Redis" : "FusionCache+Memory";

    public async Task<bool> PingAsync(CancellationToken ct = default)
    {
        if (_muxer is null || !_muxer.IsConnected) return false;
        try
        {
            await _muxer.GetDatabase().PingAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        var maybe = await _fusion.TryGetAsync<T>(key, token: ct);
        return maybe.HasValue ? maybe.Value : default;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
    {
        var entryOptions = CreateDefaultEntryOptions()
            .SetDuration(ttl)
            .SetDistributedCacheDuration(TimeSpan.FromDays(7));
        await _fusion.SetAsync(key, value, entryOptions, token: ct);
    }

    public async Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? l1Ttl = null,
        TimeSpan? l2Ttl = null,
        CancellationToken ct = default)
    {
        var entryOptions = CreateDefaultEntryOptions();
        if (l1Ttl.HasValue) entryOptions.SetDuration(l1Ttl.Value);
        if (l2Ttl.HasValue) entryOptions.SetDistributedCacheDuration(l2Ttl.Value);
        return await _fusion.GetOrSetAsync<T>(
            key,
            async (ctx, token) => await factory(token),
            entryOptions,
            token: ct);
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        await _fusion.RemoveAsync(key, token: ct);
    }

    public async Task<bool> TryAcquireLockAsync(string lockKey, TimeSpan ttl, CancellationToken ct = default)
    {
        var fullKey = _prefix + "lock:" + lockKey;
        if (_muxer is { IsConnected: true })
        {
            try
            {
                return await _muxer.GetDatabase().StringSetAsync(fullKey, "1", ttl, When.NotExists);
            }
            catch
            {
                // fall through to memory lock
            }
        }

        if (_memory.TryGetValue(fullKey, out _)) return false;
        _memory.Set(fullKey, true, ttl);
        return true;
    }

    public void Dispose()
    {
        _fusion.Dispose();
        _muxer?.Dispose();
    }
}
