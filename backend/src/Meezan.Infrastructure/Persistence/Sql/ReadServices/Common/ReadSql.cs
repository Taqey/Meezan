using Dapper;
using System.Data.Common;
using System.Globalization;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

/// <summary>Shared by the Dapper read services.</summary>
internal static class ReadSql
{
    static ReadSql() => SqlMapper.AddTypeHandler(new DateOnlyHandler());

    /// <summary>The names of the request's language: NameEn or NameAr.</summary>
    public static bool IsEnglish => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en";

    public static string Language => IsEnglish ? "en" : "ar";

    public static Task<SqlMapper.GridReader> QueryManyAsync(DbConnection connection, string sql, object parameters, DbTransaction? transaction, CancellationToken cancellationToken) =>
        connection.QueryMultipleAsync(new CommandDefinition(sql, parameters, transaction, cancellationToken: cancellationToken));

    public static async Task<List<T>> ListAsync<T>(DbConnection connection, string sql, object? parameters, CancellationToken cancellationToken) =>
        (await connection.QueryAsync<T>(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken))).AsList();

    public static Task<T?> FirstAsync<T>(DbConnection connection, string sql, object? parameters, CancellationToken cancellationToken) =>
        connection.QueryFirstOrDefaultAsync<T>(new CommandDefinition(sql, parameters, cancellationToken: cancellationToken));
}
