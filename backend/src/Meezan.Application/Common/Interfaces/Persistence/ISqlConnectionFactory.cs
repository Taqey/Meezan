using System.Data.Common;

namespace Meezan.Application.Common.Interfaces.Persistence;

/// <summary>Open connections for read services (Dapper only).</summary>
public interface ISqlConnectionFactory
{
    ValueTask<DbConnection> OpenAsync(CancellationToken cancellationToken = default);
}
