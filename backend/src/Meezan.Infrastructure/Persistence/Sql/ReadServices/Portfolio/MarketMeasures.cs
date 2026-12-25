using Meezan.Application.Features.Portfolio.Common.Models;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Portfolio;

internal static class MarketMeasures
{
    private const string Pound = "EGP";

    /// <summary>Null without two sound years of the index: nothing else may stand in for the market, and one wrong value of it would spoil every share.</summary>
    public static MarketMeasure? Build(IEnumerable<PricedStockRow> stocks, IReadOnlyDictionary<string, IReadOnlyList<(DateOnly Day, double Price)>> series, IReadOnlyList<(DateOnly Day, double Price)> index, IReadOnlyDictionary<string, decimal> cash)
    {
        var market = WeeklyReturns.Of(index);
        if (market.Count < StockStatistics.MinWeeks || StockStatistics.HasBreak(index)) return null;

        var byDay = index.ToDictionary(x => x.Day, x => x.Price);
        var (fits, refused, yields) = (new List<StockFit>(), new Dictionary<string, StockRefusal>(), new Dictionary<string, double>());
        foreach (var stock in stocks)
        {
            var measure = stock.Currency == Pound ? StockStatistics.Measure(stock.Ticker, stock.Price, series.GetValueOrDefault(stock.Ticker, []), byDay) : new(null, StockRefusal.ForeignCurrency);
            if (measure.Fit is { } fit) fits.Add(fit);
            else refused[stock.Ticker] = measure.Refusal!.Value;
            if (cash.TryGetValue(stock.Ticker, out var paid)) yields[stock.Ticker] = (double)(paid / stock.Price);
        }

        var risks = ExpectedReturns.Estimate(fits, market.Average() * WeeklyReturns.PerYear, yields);
        return new(StockStatistics.YearlyVariance(market), risks.ToDictionary(x => x.Ticker), fits.ToDictionary(x => x.Ticker, x => x.Weeks), refused);
    }
}
