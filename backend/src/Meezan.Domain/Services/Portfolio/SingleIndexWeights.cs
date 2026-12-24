using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Portfolio;

/// <summary>Elton-Gruber cut-off on the single-index model.</summary>
public static class SingleIndexWeights
{
    private const double MinBeta = 1e-4;

    /// <returns>Empty when no stock beats the safe rate.</returns>
    public static Dictionary<string, double> Calculate(PortfolioInput input)
    {
        var ranked = input.Stocks
            .Where(s => s.Beta > MinBeta && s.ExpectedReturn > input.RiskFree)
            .Select(s => (Stock: s, Treynor: (s.ExpectedReturn - input.RiskFree) / s.Beta))
            .OrderByDescending(s => s.Treynor)
            .ToList();
        var (cutOff, included) = CutOff(ranked, input);

        var weights = ranked.Take(included)
            .Select(s => (s.Stock.Ticker, Weight: s.Stock.Beta / s.Stock.ResidualVariance * (s.Treynor - cutOff)))
            .Where(s => s.Weight > 0)
            .ToList();
        var total = weights.Sum(s => s.Weight);
        return weights.ToDictionary(s => s.Ticker, s => s.Weight / total);
    }

    private static (double CutOff, int Included) CutOff(List<(StockRisk Stock, double Treynor)> ranked, PortfolioInput input)
    {
        double excess = 0, spread = 0, cutOff = 0;
        var included = 0;
        for (var i = 0; i < ranked.Count; i++)
        {
            var (stock, treynor) = ranked[i];
            excess += (stock.ExpectedReturn - input.RiskFree) * stock.Beta / stock.ResidualVariance;
            spread += stock.Beta * stock.Beta / stock.ResidualVariance;
            var candidate = input.MarketVariance * excess / (1 + input.MarketVariance * spread);
            if (treynor > candidate && (included == 0 || candidate > cutOff)) (cutOff, included) = (candidate, i + 1);
        }

        return (cutOff, included);
    }
}
