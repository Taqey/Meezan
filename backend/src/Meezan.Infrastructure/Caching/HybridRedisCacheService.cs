using System.Text.Json;
using Meezan.Application.Common.Interfaces.Caching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace Meezan.Infrastructure.Caching;

/// <summary>
/// L2 Distributed Cache backed by Redis Cloud with transparent IMemoryCache fallback.
/// </summary>
public sealed class HybridRedisCacheService : IMarketCacheService, IDisposable
{
    private readonly IMemoryCache _memory;
    private readonly ILogger<HybridRedisCacheService> _logger;
    private readonly string _prefix;
    private readonly ConnectionMultiplexer? _muxer;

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
                _logger.LogWarning(ex, "Redis connection failed during startup; falling back to IMemoryCache.");
            }
        }
    }

    public string ProviderName => _muxer is { IsConnected: true } ? "Redis" : "MemoryFallback";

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
        var fullKey = _prefix + key;
        if (_muxer is { IsConnected: true })
        {
            try
            {
                var val = await _muxer.GetDatabase().StringGetAsync(fullKey);
                if (val.HasValue)
                    return JsonSerializer.Deserialize<T>(val.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Redis GET failed for {Key}", fullKey);
            }
        }

        return _memory.TryGetValue(fullKey, out T? cached) ? cached : default;
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default)
    {
        var fullKey = _prefix + key;
        _memory.Set(fullKey, value, ttl);

        if (_muxer is { IsConnected: true })
        {
            try
            {
                var json = JsonSerializer.Serialize(value);
                await _muxer.GetDatabase().StringSetAsync(fullKey, json, ttl);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Redis SET failed for {Key}", fullKey);
            }
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        var fullKey = _prefix + key;
        _memory.Remove(fullKey);
        if (_muxer is { IsConnected: true })
        {
            try
            {
                await _muxer.GetDatabase().KeyDeleteAsync(fullKey);
            }
            catch
            {
                // ignore
            }
        }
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

    public void Dispose() => _muxer?.Dispose();
}
