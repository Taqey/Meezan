using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Shariah.Queries.GetAdminShariah;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Shariah;

internal sealed class ShariahAdminReadService(ISqlConnectionFactory connections) : IShariahAdminReadService
{
    private const string Sql = """
        SELECT s.Id, COALESCE(v.State, 'unknown') AS State, COALESCE(v.DecidedBy, '[]') AS DecidedBy, COALESCE(v.IsManual, 0) AS IsManual, COALESCE(v.HasBoard, 0) AS HasBoard,
               v.ActivityOk, v.ActivityAr, v.ActivityEn, v.ProhibitedIncomePct, v.InterestDebtPct, v.MusaffaRatePct, v.SpRatePct, v.AaoifiIncomePerShare, v.FaisalRatePct, v.DecidedAt
        FROM market.Stocks s LEFT JOIN market.ShariahVerdicts v ON v.StockId = s.Id WHERE s.Ticker = @Ticker;

        SELECT o.Source, o.State, o.Percentage, o.Note, o.SourceUpdatedOn, o.FetchedAt
        FROM market.ShariahOpinions o JOIN market.Stocks s ON s.Id = o.StockId WHERE s.Ticker = @Ticker ORDER BY o.Source;
        """;

    public async Task<AdminShariahDto?> GetAsync(string ticker, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var grid = await ReadSql.QueryManyAsync(connection, Sql, new { Ticker = ticker }, null, cancellationToken);
        if (await grid.ReadFirstOrDefaultAsync<VerdictRow>() is not { } verdict) return null;
        return verdict.ToDto([.. (await grid.ReadAsync<OpinionRow>()).Select(x => x.ToDto())]);
    }
}
