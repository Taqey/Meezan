using Dapper;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Queries.GetAdminIndices;
using Meezan.Application.Features.Indices.Queries.GetIndexMembers;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Indices;

internal sealed class IndexAdminReadService(ISqlConnectionFactory connections) : IIndexAdminReadService
{
    private const string IndicesSql = """
        SELECT i.Code, CASE WHEN @Lang = 'en' THEN i.NameEn ELSE i.NameAr END AS Name, COUNT(c.StockId) AS Stocks, SUM(c.WeightPct) AS WeightsTotal, i.Value, i.AsOf AS ValuedAt
        FROM market.Indices i LEFT JOIN market.IndexConstituents c ON c.IndexId = i.Id
        GROUP BY i.Id, i.Code, i.NameEn, i.NameAr, i.Value, i.AsOf ORDER BY i.Id;
        """;

    private const string MembersSql = """
        SELECT i.Id FROM market.Indices i WHERE i.Code = @Code;

        SELECT s.Ticker, CASE WHEN @Lang = 'en' THEN s.NameEn ELSE s.NameAr END AS Name, c.WeightPct
        FROM market.IndexConstituents c JOIN market.Indices i ON i.Id = c.IndexId JOIN market.Stocks s ON s.Id = c.StockId
        WHERE i.Code = @Code ORDER BY c.WeightPct DESC, s.Ticker OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

        SELECT COUNT(*) FROM market.IndexConstituents c JOIN market.Indices i ON i.Id = c.IndexId WHERE i.Code = @Code;
        """;

    public async Task<IReadOnlyList<AdminIndexDto>> GetIndicesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var rows = await ReadSql.ListAsync<AdminIndexDto>(connection, IndicesSql, new { Lang = ReadSql.Language }, cancellationToken);
        return [.. rows.Select(x => x with { ValuedAt = WireText.Utc(x.ValuedAt) })];
    }

    public async Task<PageDto<AdminIndexMemberDto>?> GetMembersAsync(string code, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var parameters = new { Lang = ReadSql.Language, Code = code, Skip = (page - 1) * pageSize, Take = pageSize };
        await using var grid = await ReadSql.QueryManyAsync(connection, MembersSql, parameters, null, cancellationToken);
        if (await grid.ReadFirstOrDefaultAsync<int?>() is null) return null;
        var rows = (await grid.ReadAsync<AdminIndexMemberDto>()).AsList();
        return new(rows, page, pageSize, await grid.ReadSingleAsync<int>());
    }
}
