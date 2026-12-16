using System.Data;

namespace Meezan.Application.Common.Interfaces.Persistence;

/// <summary>
/// Opens read-optimized SQL connections for CQRS Dapper queries.
/// </summary>
public interface ISqlConnectionFactory
{
    Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken cancellationToken = default);
}
