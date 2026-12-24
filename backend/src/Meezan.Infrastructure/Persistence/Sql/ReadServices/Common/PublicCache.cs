using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using System.Data.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

/// <summary>A cached read that opens its own connection only when the value is missing.</summary>
internal static class PublicCache
{
    public static ValueTask<T> ReadAsync<T>(this IAppCache cache, ISqlConnectionFactory connections, string key, CachePolicy policy, IReadOnlyCollection<string> tags, Func<DbConnection, CancellationToken, Task<T>> read, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(key, policy, tags, async token =>
        {
            await using var connection = await connections.OpenAsync(token);
            return await read(connection, token);
        }, cancellationToken);
}
