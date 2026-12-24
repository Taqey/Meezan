using Dapper;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Microsoft.Data.SqlClient;
using System.Data.Common;

namespace Meezan.Infrastructure.Persistence.Sql;

public sealed class SqlConnectionFactory(string connectionString) : ISqlConnectionFactory
{
    static SqlConnectionFactory() => SqlMapper.AddTypeHandler(new DateOnlyHandler());

    public async ValueTask<DbConnection> OpenAsync(CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
