using Dapper;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Search;

namespace Meezan.Infrastructure.Persistence.Dapper.Queries;

public sealed class DapperPublicSearchReadQuery : IPublicSearchReadQuery
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public DapperPublicSearchReadQuery(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<PublicSearchResultDto> SearchAsync(string term, CancellationToken ct = default)
    {
        var like = $"%{term.Trim()}%";
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

        const string sql = """
            SELECT TOP (5) Id, Slug, NameAr, NameEn, Return1Y, IsIslamic
            FROM Funds
            WHERE IsActive = 1 AND (NameAr LIKE @Like OR NameEn LIKE @Like OR Code LIKE @Like)
            ORDER BY Return1Y DESC;

            SELECT TOP (5) Id, Ticker, NameAr, NameEn
            FROM Stocks
            WHERE IsActive = 1 AND (Ticker LIKE @Like OR NameAr LIKE @Like OR NameEn LIKE @Like);

            SELECT TOP (3) Id, Code, NameAr, NameEn
            FROM Indices
            WHERE Code LIKE @Like OR NameAr LIKE @Like OR NameEn LIKE @Like;
            """;

        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new { Like = like }, cancellationToken: ct));
        var funds = (await multi.ReadAsync<PublicSearchFundItemDto>()).AsList();
        var stocks = (await multi.ReadAsync<PublicSearchStockItemDto>()).AsList();
        var indices = (await multi.ReadAsync<PublicSearchIndexItemDto>()).AsList();

        return new PublicSearchResultDto(funds, stocks, indices);
    }
}
