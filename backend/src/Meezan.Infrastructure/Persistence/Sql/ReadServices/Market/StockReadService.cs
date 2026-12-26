using Dapper;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Shariah.Common.Models;
using Meezan.Application.Features.Shariah.Queries.GetStockShariah;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Application.Features.Stocks.Queries.GetStock;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market;

internal sealed class StockReadService(ISqlConnectionFactory connections, MeezanMongoContext mongo, IPriceSeriesReadService prices, IStockEventReadService events, IAppCache cache, TimeProvider time) : IStockReadService
{
    private const int MostDividends = 6;

    private const string AllSql = """
        SELECT s.Id, s.Ticker, s.NameAr, s.NameEn, s.Logo, s.Currency, s.SectorId, q.Price, q.ChangePct, q.MarketCap, f.Pe, f.Peg, f.Pb, f.Eps, v.GapPct, v.Method, h.State
        FROM market.Stocks s
        LEFT JOIN market.StockQuotes q ON q.StockId = s.Id
        LEFT JOIN market.StockFundamentals f ON f.StockId = s.Id
        LEFT JOIN market.StockValuations v ON v.StockId = s.Id
        LEFT JOIN market.ShariahVerdicts h ON h.StockId = s.Id
        WHERE s.IsActive = 1;

        SELECT c.StockId, i.Code FROM market.IndexConstituents c JOIN market.Indices i ON i.Id = c.IndexId ORDER BY i.Id;
        """;

    private const string OneSql = """
        SELECT s.Ticker, CASE WHEN @Lang = 'en' THEN s.NameEn ELSE s.NameAr END AS Name, s.Logo, s.Currency, s.SectorId,
               CASE WHEN @Lang = 'en' THEN x.NameEn ELSE x.NameAr END AS Sector, x.IsFinancial,
               q.Price, q.ChangePct, q.[Open], q.High, q.Low, q.MarketCap, f.Eps, f.Bvps, f.Pe, f.Pb, f.Peg, f.EarningsGrowthPct, f.RevenueGrowthPct, f.GrowthAsOf,
               l.S2, l.S1, l.[Pivot], l.R1, l.R2, h.State, h.HasBoard
        FROM market.Stocks s
        LEFT JOIN market.Sectors x ON x.Id = s.SectorId
        LEFT JOIN market.StockQuotes q ON q.StockId = s.Id
        LEFT JOIN market.StockFundamentals f ON f.StockId = s.Id
        LEFT JOIN market.StockLevels l ON l.StockId = s.Id
        LEFT JOIN market.ShariahVerdicts h ON h.StockId = s.Id
        WHERE s.Ticker = @Ticker AND s.IsActive = 1;

        SELECT i.Code FROM market.IndexConstituents c JOIN market.Indices i ON i.Id = c.IndexId JOIN market.Stocks s ON s.Id = c.StockId WHERE s.Ticker = @Ticker ORDER BY i.Id;
        """;

    private const string VerdictSql = """
        SELECT s.Ticker, h.State, h.DecidedBy, h.ActivityOk, h.HasBoard, h.ProhibitedIncomePct, h.InterestDebtPct, h.AaoifiIncomePerShare
        FROM market.Stocks s LEFT JOIN market.ShariahVerdicts h ON h.StockId = s.Id WHERE s.Ticker = @Ticker AND s.IsActive = 1;

        SELECT o.Source, o.State, CASE WHEN @Lang = 'en' THEN NULL ELSE o.Note END AS Note
        FROM market.ShariahOpinions o JOIN market.Stocks s ON s.Id = o.StockId WHERE s.Ticker = @Ticker ORDER BY o.Id;
        """;

    private const string RatesSql = """
        SELECT s.Ticker, h.MusaffaRatePct, h.SpRatePct, h.AaoifiIncomePerShare
        FROM market.Stocks s LEFT JOIN market.ShariahVerdicts h ON h.StockId = s.Id WHERE s.Ticker = @Ticker AND s.IsActive = 1;
        """;

    private const string IndicesSql = """
        SELECT i.Code, CASE WHEN @Lang = 'en' THEN i.NameEn ELSE i.NameAr END AS Name, i.Value, i.ChangePct, i.AsOf,
               (SELECT COUNT(*) FROM market.IndexConstituents c WHERE c.IndexId = i.Id) AS Stocks
        FROM market.Indices i ORDER BY i.Id;
        """;

    private const string SectorsSql = """
        SELECT s.Id, CASE WHEN @Lang = 'en' THEN s.NameEn ELSE s.NameAr END AS Name, s.Icon FROM market.Sectors s ORDER BY s.Id;
        """;

    private const string MarksSql = """
        SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM app.Favourites f WHERE f.UserId = @UserId AND f.StockId = s.Id) THEN 1 ELSE 0 END AS bit) AS IsFavourite,
               CAST(CASE WHEN EXISTS (SELECT 1 FROM money.PortfolioPicks p WHERE p.UserId = @UserId AND p.StockId = s.Id) THEN 1 ELSE 0 END AS bit) AS IsPicked
        FROM market.Stocks s WHERE s.Ticker = @Ticker;
        """;

    public async Task<IReadOnlyList<StockCard>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await cache.ReadAsync<List<StockCard>>(connections, "market:stocks", CachePolicy.Market, [CacheTags.Stocks, CacheTags.Shariah, CacheTags.Indices], async (connection, token) =>
        {
            await using var grid = await ReadSql.QueryManyAsync(connection, AllSql, new { }, null, token);
            var rows = (await grid.ReadAsync<StockCardRow>()).AsList();
            var indices = (await grid.ReadAsync<IndexMemberRow>()).ToLookup(m => m.StockId, m => m.Code);
            return [.. rows.Select(r => r.ToCard([.. indices[r.Id]]))];
        }, cancellationToken);

    public async Task<StockDetailDto?> GetAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var (code, language) = (ticker.ToUpperInvariant(), ReadSql.Language);
        return await cache.ReadAsync<StockDetailDto?>(connections, $"market:stock:{code}:{language}", CachePolicy.Detail, [CacheTags.Stock(code)], async (connection, token) =>
        {
            await using var grid = await ReadSql.QueryManyAsync(connection, OneSql, new { Ticker = code, Lang = language }, null, token);
            if (await grid.ReadFirstOrDefaultAsync<StockRow>() is not { } row) return null;
            var indices = (await grid.ReadAsync<string>()).AsList();
            return row.ToDto(indices, await prices.OfferedAsync(PriceSeriesKind.Stock, code, token), await events.GetDividendsAsync(code, MostDividends, token));
        }, cancellationToken);
    }

    public async Task<ShariahReportDto?> GetShariahAsync(string ticker, CancellationToken cancellationToken = default)
    {
        var (code, language) = (ticker.ToUpperInvariant(), ReadSql.Language);
        return await cache.ReadAsync<ShariahReportDto?>(connections, $"market:shariah:{code}:{language}", CachePolicy.Reference, [CacheTags.Shariah, CacheTags.Stock(code)], async (connection, token) =>
        {
            await using var grid = await ReadSql.QueryManyAsync(connection, VerdictSql, new { Ticker = code, Lang = language }, null, token);
            if (await grid.ReadFirstOrDefaultAsync<VerdictRow>() is not { } verdict) return null;
            var opinions = (await grid.ReadAsync<OpinionRow>()).AsList();
            var standards = await mongo.ShariahReports.Find(r => r.Ticker == code).SortByDescending(r => r.On).Project(r => r.Standards).FirstOrDefaultAsync(token) ?? [];
            return ShariahReports.Build(verdict, opinions, standards);
        }, cancellationToken);
    }

    public async Task<PurificationRates?> GetPurificationRatesAsync(string ticker, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.FirstAsync<RatesRow>(connection, RatesSql, new { Ticker = ticker }, cancellationToken) is { } rates
            ? new(rates.MusaffaRatePct, rates.SpRatePct, rates.AaoifiIncomePerShare)
            : null;
    }

    public async Task<IReadOnlyList<IndexRowDto>> GetIndicesAsync(CancellationToken cancellationToken = default)
    {
        var language = ReadSql.Language;
        return await cache.ReadAsync(connections, $"market:indices:{language}", CachePolicy.Market, [CacheTags.Indices], async (connection, token) =>
        {
            var rows = await ReadSql.ListAsync<IndexRow>(connection, IndicesSql, new { Lang = language }, token);
            var newest = rows.Max(r => r.AsOf);
            var list = new List<IndexRowDto>(rows.Count);
            foreach (var row in rows) list.Add(row.ToDto(newest, time.CairoToday(), await prices.OfferedAsync(PriceSeriesKind.Index, row.Code, token)));
            return list;
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<SectorRowDto>> GetSectorsAsync(CancellationToken cancellationToken = default)
    {
        var language = ReadSql.Language;
        return await cache.ReadAsync(connections, $"market:sectors:{language}", CachePolicy.Reference, [CacheTags.Sectors], async (connection, token) =>
            (await ReadSql.ListAsync<SectorRow>(connection, SectorsSql, new { Lang = language }, token)).ConvertAll(r => new SectorRowDto(r.Id, r.Name, r.Icon, 0)), cancellationToken);
    }

    public async Task<StockMarks> GetMarksAsync(string userId, string ticker, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.FirstAsync<StockMarks>(connection, MarksSql, new { UserId = userId, Ticker = ticker }, cancellationToken) ?? new(false, false);
    }
}
