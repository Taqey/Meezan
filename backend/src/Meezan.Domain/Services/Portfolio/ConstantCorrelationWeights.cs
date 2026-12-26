namespace Meezan.Domain.Services.Portfolio;

/// <summary>Elton, Gruber and Padberg on the constant correlation model, without short sales.</summary>
public static class ConstantCorrelationWeights
{
    /// <summary>Ranked by excess return ÷ volatility, with C = ρ ÷ (1 − ρ + iρ) × the sum of the first i rank values, and Z = (rank value − C*) ÷ ((1 − ρ) × volatility).</summary>
    /// <returns>Empty when no share beats the safe rate.</returns>
    public static Dictionary<string, double> Calculate(PortfolioInput input)
    {
        var ranked = input.Stocks.Where(s => s.Volatility > 0)
            .Select(s => (Stock: s, Value: (s.ExpectedReturn - input.RiskFree) / s.Volatility))
            .Where(s => s.Value > 0).OrderByDescending(s => s.Value).ToList();
        double sum = 0, cutOff = 0;
        var selected = new List<(Stocks.StockRisk Stock, double Value)>();
        for (var i = 0; i < ranked.Count; i++)
        {
            sum += ranked[i].Value;
            var next = input.Correlation / (1 - input.Correlation + (i + 1) * input.Correlation) * sum;
            if (ranked[i].Value <= next) break;
            cutOff = next;
            selected.Add(ranked[i]);
        }

        if (selected.Count == 0) return [];
        return Shares.Of(selected.Select(s => (s.Stock.Ticker, (s.Value - cutOff) / ((1 - input.Correlation) * s.Stock.Volatility))));
    }
}
