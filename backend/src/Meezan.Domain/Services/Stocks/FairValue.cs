using Meezan.Domain.Enums.Stocks;

namespace Meezan.Domain.Services.Stocks;

/// <summary>The first value is the one shown: PEG when there is one, Graham otherwise.</summary>
public static class FairValue
{
    private const double GrahamFactor = 22.5;

    public static IReadOnlyList<FairValueResult> Calculate(FairValueInput input)
    {
        if (input.Price is not > 0 || HasMixedUnits(input)) return [];

        var values = new List<FairValueResult>(2);
        if (input is { Peg: > 0, EarningsGrowthPct: > 0 }) values.Add(Compare(FairMethod.Peg, input.Price.Value / input.Peg.Value, input.Price.Value));
        if (input is { Eps: > 0, Bvps: > 0 }) values.Add(Compare(FairMethod.Graham, Graham(input.Eps.Value, input.Bvps.Value), input.Price.Value));
        return values;
    }

    /// <summary>A P/E under 1 means the earnings are not in the currency of the price.</summary>
    public static bool HasMixedUnits(FairValueInput input) => input.IsDollar || input.Pe is > 0 and < 1;

    private static decimal Graham(decimal eps, decimal bvps) => (decimal)Math.Sqrt(GrahamFactor * (double)eps * (double)bvps);

    private static FairValueResult Compare(FairMethod method, decimal value, decimal price) =>
        new(method, decimal.Round(value, 2, MidpointRounding.AwayFromZero), decimal.Round((price / value - 1) * 100, 1, MidpointRounding.AwayFromZero));
}
