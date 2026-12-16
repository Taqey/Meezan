namespace Meezan.Application.Common.Interfaces.Caching;

/// <summary>
/// Distributed L2 cache abstraction backed by Redis Cloud with automatic
/// in-memory fallback when Redis is unavailable.
/// </summary>
public interface IMarketCacheService
{
    string ProviderName { get; }
    Task<bool> PingAsync(CancellationToken ct = default);
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default);
    Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? l1Ttl = null,
        TimeSpan? l2Ttl = null,
        CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
    Task<bool> TryAcquireLockAsync(string lockKey, TimeSpan ttl, CancellationToken ct = default);
}
