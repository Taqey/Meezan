using Meezan.Domain.Common;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Domain.Services.Portfolio;

/// <summary>Splits an amount over stocks the user picked, in whole shares. It never picks a stock.</summary>
public static class PortfolioOptimizer
{
    private const int FallbackSize = 3;

    /// <returns>Null with fewer than two stocks.</returns>
    public static PortfolioResult? Optimize(PortfolioInput input)
    {
        if (input.Stocks.Count < 2) return null;

        var weights = input.Model == PortfolioModel.ConstantCorrelation ? ConstantCorrelationWeights.Calculate(input) : SingleIndexWeights.Calculate(input);
        var fallback = weights.Count == 0;
        if (fallback) weights = LeastBad(input);
        WeightCap.Apply(weights, [.. input.Stocks.OrderByDescending(s => Reward(s, input)).Select(s => s.Ticker)], input.CapPercent);

        var weighted = input.Stocks.Select(s => (Stock: s, Weight: weights.GetValueOrDefault(s.Ticker))).OrderByDescending(s => s.Weight).ToList();
        PortfolioRow[] rows = [.. weighted.Select(s => Row(s.Stock, s.Weight, input.Amount))];
        var used = rows.Sum(r => r.Cost);

        var expected = weighted.Sum(s => s.Weight * s.Stock.ExpectedReturn);
        var volatility = Math.Sqrt(input.Model == PortfolioModel.ConstantCorrelation ? ConstantCorrelationVariance(weighted, input.Correlation) : SingleIndexVariance(weighted, input.MarketVariance));
        var sharpe = volatility > 0 ? Rounding.Money((expected - input.RiskFree) / volatility) : 0;
        return new(rows, used, input.Amount - used, Rounding.Money(expected * 100), Rounding.Money(volatility * 100), sharpe, fallback);
    }

    private static double SingleIndexVariance(List<(StockRisk Stock, double Weight)> stocks, double marketVariance)
    {
        var beta = stocks.Sum(s => s.Weight * s.Stock.Beta);
        return beta * beta * marketVariance + stocks.Sum(s => s.Weight * s.Weight * s.Stock.ResidualVariance);
    }

    private static double ConstantCorrelationVariance(List<(StockRisk Stock, double Weight)> stocks, double correlation)
    {
        var together = stocks.Sum(s => s.Weight * s.Stock.Volatility);
        return (1 - correlation) * stocks.Sum(s => s.Weight * s.Weight * s.Stock.Volatility * s.Stock.Volatility) + correlation * together * together;
    }

    private static PortfolioRow Row(StockRisk stock, double weight, decimal amount)
    {
        var shares = stock.Price > 0 ? (int)Math.Floor((double)amount * weight / (double)stock.Price + 1e-9) : 0;
        return new(stock.Ticker, Rounding.HalfUp(weight * 1000) / 10, shares, shares * stock.Price);
    }

    private static double Reward(StockRisk stock, PortfolioInput input) => stock.Volatility > 0 ? (stock.ExpectedReturn - input.RiskFree) / stock.Volatility : double.NegativeInfinity;

    private static Dictionary<string, double> LeastBad(PortfolioInput input)
    {
        var chosen = input.Stocks
            .OrderByDescending(s => Reward(s, input))
            .Take(FallbackSize)
            .ToList();
        return chosen.ToDictionary(s => s.Ticker, _ => 1d / chosen.Count);
    }
}
