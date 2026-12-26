namespace Meezan.Domain.Services.Portfolio;

/// <summary>Elton, Gruber and Padberg on the single index model, without short sales.</summary>
public static class SingleIndexWeights
{
    private const double MinBeta = 1e-4;

    /// <summary>
    /// Ranked by excess return ÷ beta. A share is in while its rank value passes the cut-off C, and Z = beta ÷ own variance × (rank value − C*).
    /// A share that does not move with the index has no rank value and stays out.
    /// </summary>
    /// <returns>Empty when no share beats the safe rate.</returns>
    public static Dictionary<string, double> Calculate(PortfolioInput input)
    {
        var ranked = input.Stocks.Where(s => s.Beta > MinBeta && s.ResidualVariance > 0)
            .Select(s => (Stock: s, Value: (s.ExpectedReturn - input.RiskFree) / s.Beta))
            .Where(s => s.Value > 0).OrderByDescending(s => s.Value).ToList();
        double excess = 0, spread = 0, cutOff = 0;
        var selected = new List<(Stocks.StockRisk Stock, double Value)>();
        foreach (var item in ranked)
        {
            var (stock, value) = item;
            excess += (stock.ExpectedReturn - input.RiskFree) * stock.Beta / stock.ResidualVariance;
            spread += stock.Beta * stock.Beta / stock.ResidualVariance;
            var next = input.MarketVariance * excess / (1 + input.MarketVariance * spread);
            if (value <= next) break;
            cutOff = next;
            selected.Add(item);
        }

        if (selected.Count == 0) return [];
        return Shares.Of(selected.Select(s => (s.Stock.Ticker, s.Stock.Beta / s.Stock.ResidualVariance * (s.Value - cutOff))));
    }
}
