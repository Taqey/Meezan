using Meezan.Application.Common.Models.Caching;

namespace Meezan.Infrastructure.Caching;

public interface IFundCacheStateStore
{
    string Prefix { get; }
    Task<long> GetDatasetVersionAsync(string dataset, CancellationToken ct = default);
    string BuildVersionedKey(string dataset, long version);
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan l1Ttl, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
    Task BumpVersionAsync(string dataset, CancellationToken ct = default);
    Task ClearAllAsync(CancellationToken ct = default);
    void RecordL1Hit();
    void RecordL1Miss();
    void RecordL2Miss();
    void RecordRebuild();
    Task<CacheStatusDto> GetStatusAsync(CancellationToken ct = default);
}
