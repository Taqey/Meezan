namespace Meezan.Domain.Services;

public static class PegCalculator
{
    /// <summary>
    /// Computes PEG Ratio = P/E / Growth(%). Returns null if P/E or growth is null or <= 0.
    /// </summary>
    public static decimal? Compute(decimal? peRatio, decimal? growthPct)
    {
        if (!peRatio.HasValue || !growthPct.HasValue) return null;
        if (peRatio.Value <= 0m || growthPct.Value <= 0m) return null;
        return Math.Round(peRatio.Value / growthPct.Value, 2, MidpointRounding.AwayFromZero);
    }
}
