using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Portfolio;

/// <summary>Puts shares the user picked in order. It says who is higher in the calculation, never which to buy.</summary>
public static class StockRanking
{
    private const double MinBeta = 1e-4;

    /// <summary>
    /// By return above the safe rate for each unit of risk: the order of the constant correlation model, and the right one for a share kept alone.
    /// The place by beta, the order of the single index model, comes beside it.
    /// </summary>
    public static List<StockRank> Rank(IReadOnlyList<StockRisk> stocks, double riskFree)
    {
        var byMarket = stocks.Where(x => x.Beta > MinBeta).OrderByDescending(x => (x.ExpectedReturn - riskFree) / x.Beta).Select(x => x.Ticker).ToList();
        return [.. stocks
            .Select(x => new StockRank(x.Ticker, x.Volatility > 0 ? (x.ExpectedReturn - riskFree) / x.Volatility : 0, byMarket.IndexOf(x.Ticker) is >= 0 and var at ? at + 1 : null))
            .OrderByDescending(x => x.Reward)];
    }
}
