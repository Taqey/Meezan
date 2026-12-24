using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Portfolio.Common.Models;
using Meezan.Domain.Services.Stocks;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Portfolio;

internal sealed class PortfolioReadService(ISqlConnectionFactory connections, MeezanMongoContext mongo, IStockEventReadService events, IAppCache cache, TimeProvider time) : IPortfolioReadService
{
    private const int Years = 3;
    private const string StockKind = "stock";
    private const string IndexKind = "index";

    /// <summary>The market every share is measured against.</summary>
    private const string Market = "EGX30";

    private const string PicksSql = """
        SELECT s.Ticker FROM money.PortfolioPicks p JOIN market.Stocks s ON s.Id = p.StockId WHERE p.UserId = @UserId ORDER BY p.AddedAt, s.Ticker;
        """;

    private const string PricesSql = """
        SELECT s.Ticker, q.Price, s.Currency FROM market.Stocks s JOIN market.StockQuotes q ON q.StockId = s.Id WHERE s.IsActive = 1 AND q.Price > 0;
        """;

    public async Task<IReadOnlyList<string>> GetPicksAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.ListAsync<string>(connection, PicksSql, new { UserId = userId }, cancellationToken);
    }

    public async Task<PortfolioRisk?> GetRiskAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default)
    {
        if (await cache.GetOrCreateAsync("portfolio:measure", CachePolicy.History, [CacheTags.Stocks, CacheTags.Indices], MeasureAllAsync, cancellationToken) is not { } market) return null;

        List<StockRisk> measured = [.. tickers.Where(market.Stocks.ContainsKey).Select(x => market.Stocks[x])];
        var refused = tickers.Where(x => !market.Stocks.ContainsKey(x)).ToDictionary(x => x, x => market.Refused.GetValueOrDefault(x, StockRefusal.NoHistory));
        return new(measured, market.MarketVariance, Correlation.Average([.. measured.Select(x => market.Weeks[x.Ticker])]), refused);
    }

    private async Task<MarketMeasure?> MeasureAllAsync(CancellationToken cancellationToken)
    {
        var today = time.CairoToday();
        var from = today.AddYears(-Years);
        var documents = await mongo.PriceSeries.Find(s => (s.Kind == StockKind || (s.Kind == IndexKind && s.Code == Market)) && s.Year >= from.Year)
            .Project(s => new { s.Kind, s.Code, s.Year, s.Days }).ToListAsync(cancellationToken);
        var series = documents.GroupBy(d => (d.Kind, d.Code)).ToDictionary(
            one => one.Key,
            one => (IReadOnlyList<(DateOnly Day, double Price)>)[.. one.OrderBy(d => d.Year)
                .SelectMany(d => d.Days.Select(p => (Day: new DateOnly(d.Year, 1, 1).AddDays(p.D - 1), Price: p.V)))
                .Where(p => p.Day >= from)]);
        await using var connection = await connections.OpenAsync(cancellationToken);
        var quotes = await ReadSql.ListAsync<PricedStockRow>(connection, PricesSql, new { }, cancellationToken);
        var shares = series.Where(x => x.Key.Kind == StockKind).ToDictionary(x => x.Key.Code, x => x.Value);
        return MarketMeasures.Build(quotes, shares, series.GetValueOrDefault((IndexKind, Market), []), await events.GetCashAsync(today.AddYears(-1), today, cancellationToken));
    }
}
