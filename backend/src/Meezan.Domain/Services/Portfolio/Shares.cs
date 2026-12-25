namespace Meezan.Domain.Services.Portfolio;

internal static class Shares
{
    /// <summary>The positive values as parts of one.</summary>
    public static Dictionary<string, double> Of(IEnumerable<(string Ticker, double Value)> values)
    {
        var positive = values.Where(x => x.Value > 0).ToList();
        var total = positive.Sum(x => x.Value);
        return positive.ToDictionary(x => x.Ticker, x => x.Value / total);
    }
}
