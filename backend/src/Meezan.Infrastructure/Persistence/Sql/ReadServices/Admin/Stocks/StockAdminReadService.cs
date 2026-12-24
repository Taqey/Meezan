using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Application.Features.Stocks.Queries.GetAdminSectors;
using Meezan.Application.Features.Stocks.Queries.GetAdminStock;
using Meezan.Application.Features.Stocks.Queries.GetAdminStocks;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Stocks;

internal sealed class StockAdminReadService(ISqlConnectionFactory connections) : IStockAdminReadService
{
    private const string FilteredSql = """
        FROM (
            SELECT s.Ticker, s.NameAr, s.NameEn, s.OfficialNameAr, s.SectorId, q.Price, q.AsOf,
                   CASE WHEN s.IsActive = 0 THEN 'inactive' WHEN q.StockId IS NULL THEN 'noPrice' WHEN q.AsOf < @StaleBefore THEN 'stale' ELSE 'ok' END AS State
            FROM market.Stocks s LEFT JOIN market.StockQuotes q ON q.StockId = s.Id) x
        WHERE (@State IS NULL OR x.State = @State) AND (@SectorId IS NULL OR x.SectorId = @SectorId)
          AND (@Like IS NULL OR x.Ticker LIKE @Like ESCAPE '\' OR x.NameAr LIKE @Like ESCAPE '\' OR x.NameEn LIKE @Like ESCAPE '\' OR x.OfficialNameAr LIKE @Like ESCAPE '\')
        """;

    private const string StocksSql = """
        SELECT x.Ticker, CASE WHEN @Lang = 'en' THEN x.NameEn ELSE x.NameAr END AS Name, x.SectorId, x.State, x.Price, x.AsOf AS PricedAt
        """ + "\n" + FilteredSql + """

        ORDER BY x.Ticker OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

        SELECT COUNT(*)
        """ + "\n" + FilteredSql + ";";

    private const string StockSql = """
        SELECT s.Ticker, s.OfficialNameAr, s.OfficialNameEn, s.DisplayName, s.DisplayNameEn, s.SectorId, s.Currency, s.Logo, s.IsActive,
               q.Price, q.ChangePct, q.[Open], q.High, q.Low, q.AsOf AS PricedAt, q.Source AS PriceSource,
               f.Eps, f.Bvps, f.SharesOutstanding, f.NominalValue, f.EarningsGrowthPct, f.RevenueGrowthPct, f.AsOf AS NumbersOn
        FROM market.Stocks s LEFT JOIN market.StockQuotes q ON q.StockId = s.Id LEFT JOIN market.StockFundamentals f ON f.StockId = s.Id
        WHERE s.Ticker = @Ticker;
        """;

    private const string SectorsSql = """
        SELECT c.Id, c.NameAr, c.NameEn, c.Icon, c.IsFinancial, (SELECT COUNT(*) FROM market.Stocks s WHERE s.SectorId = c.Id AND s.IsActive = 1) AS Stocks
        FROM market.Sectors c ORDER BY c.NameEn;
        """;

    public async Task<PageDto<AdminStockRowDto>> GetStocksAsync(AdminStockFilter filter, DateTime staleBefore, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var parameters = new
        {
            Lang = ReadSql.Language,
            State = filter.State is { } state ? WireText.Of(state) : null,
            filter.SectorId,
            Like = LikePattern.Contains(filter.Q),
            StaleBefore = staleBefore,
            Skip = (filter.Page - 1) * filter.PageSize,
            Take = filter.PageSize
        };
        await using var grid = await ReadSql.QueryManyAsync(connection, StocksSql, parameters, null, cancellationToken);
        var rows = (await grid.ReadAsync<StockRow>()).Select(x => x.ToDto()).ToList();
        return new(rows, filter.Page, filter.PageSize, await grid.ReadSingleAsync<int>());
    }

    public async Task<AdminStockDto?> GetStockAsync(string ticker, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.FirstAsync<StockDetailRow>(connection, StockSql, new { Ticker = ticker }, cancellationToken))?.ToDto();
    }

    public async Task<IReadOnlyList<AdminSectorDto>> GetSectorsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.ListAsync<AdminSectorDto>(connection, SectorsSql, null, cancellationToken);
    }
}
