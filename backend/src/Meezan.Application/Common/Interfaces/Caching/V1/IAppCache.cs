namespace Meezan.Application.Common.Interfaces.Caching.V1;

/// <summary>The only way to cache. Memory first, then Redis when there is one.</summary>
public interface IAppCache
{
    /// <summary>Many callers missing the same key at once run <paramref name="factory"/> once.</summary>
    ValueTask<T> GetOrCreateAsync<T>(string key, CachePolicy policy, IReadOnlyCollection<string> tags, Func<CancellationToken, Task<T>> factory, CancellationToken cancellationToken = default);

    ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);
}
