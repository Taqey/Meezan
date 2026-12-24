namespace Meezan.Domain.Services.Stocks;

/// <summary>Classic pivot points for the next session, from the high, low and close of this one.</summary>
public static class PivotLevels
{
    private const decimal Smallest = 0.0001m;

    /// <summary>Null when a number is missing or they contradict each other.</summary>
    public static PivotLevelsResult? Calculate(decimal? high, decimal? low, decimal? close)
    {
        if (high is not > 0 || low is not > 0 || close is not > 0 || high < low || close > high || close < low) return null;

        var (h, l) = (high.Value, low.Value);
        var pivot = (h + l + close.Value) / 3;
        var digits = close < 1 ? 4 : 2;
        return new(Round(pivot - (h - l)), Round(2 * pivot - h), Round(pivot), Round(2 * pivot - l), Round(pivot + (h - l)));

        decimal Round(decimal value) => decimal.Round(Math.Max(Smallest, value), digits, MidpointRounding.AwayFromZero);
    }
}
