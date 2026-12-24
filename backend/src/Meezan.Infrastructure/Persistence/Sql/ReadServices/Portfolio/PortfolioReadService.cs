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

internal sealed class PortfolioReadService(ISqlConnectionFactory connections, MeezanMongoContext mongo, IStockReadService stocks, IAppCache cache, TimeProvider time) : IPortfolioReadService
{
    private const int Years = 3;
    private const string StockKind = "stock";

    private const string PicksSql = """
        SELECT s.Ticker FROM money.PortfolioPicks p JOIN market.Stocks s ON s.Id = p.StockId WHERE p.UserId = @UserId ORDER BY p.AddedAt, s.Ticker;
        """;

    public async Task<IReadOnlyList<string>> GetPicksAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return await ReadSql.ListAsync<string>(connection, PicksSql, new { UserId = userId }, cancellationToken);
    }

    public async Task<PortfolioRisk> GetRiskAsync(IReadOnlyCollection<string> tickers, CancellationToken cancellationToken = default)
    {
        var market = await cache.GetOrCreateAsync("portfolio:risk", CachePolicy.History, [CacheTags.Stocks], MeasureAllAsync, cancellationToken);
        var wanted = tickers.ToHashSet();
        return market with { Stocks = [.. market.Stocks.Where(s => wanted.Contains(s.Ticker))] };
    }

    /// <summary>All of them at once, because the market they are measured against is their own average.</summary>
    private async Task<PortfolioRisk> MeasureAllAsync(CancellationToken cancellationToken)
    {
        var from = time.CairoToday().AddYears(-Years);
        var documents = await mongo.PriceSeries.Find(s => s.Kind == StockKind && s.Year >= from.Year)
            .Project(s => new { s.Code, s.Year, s.Days }).ToListAsync(cancellationToken);
        var series = documents.GroupBy(d => d.Code).ToDictionary(
            stock => stock.Key,
            stock => (IReadOnlyList<(DateOnly Day, double Price)>)[.. stock.OrderBy(d => d.Year)
                .SelectMany(d => d.Days.Select(p => (Day: new DateOnly(d.Year, 1, 1).AddDays(p.D - 1), Price: p.V)))
                .Where(p => p.Day >= from)]);

        var marketReturns = StockStatistics.Market(series.Values);
        var quotes = (await stocks.GetAllAsync(cancellationToken)).Where(s => s.Price > 0);
        var measured = quotes.Select(q => series.TryGetValue(q.Ticker, out var prices) ? StockStatistics.Measure(q.Ticker, q.Price!.Value, prices, marketReturns) : null).OfType<StockRisk>();
        return new([.. measured], StockStatistics.YearlyVariance(marketReturns));
    }
}
