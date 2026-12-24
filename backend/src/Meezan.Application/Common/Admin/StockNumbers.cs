using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Common.Admin;

/// <summary>Everything that is computed from a share's price and accounts, in one place, whoever changed them.</summary>
public static class StockNumbers
{
    private const string Dollar = "USD";

    /// <summary>Above this a ratio says nothing, and the column would not hold it.</summary>
    private const decimal LargestRatio = 9999;

    public static void Revalue(Stock stock, DateTime now)
    {
        var (price, numbers) = (stock.Quote?.Price, stock.Fundamentals);
        if (stock.Quote is not null && price * numbers?.SharesOutstanding is { } value) stock.Quote.MarketCap = decimal.Round(value, 2);
        if (numbers is not null) UpdateRatios(numbers, price);

        var values = FairValue.Calculate(new(price, numbers?.Pe, numbers?.Peg, numbers?.EarningsGrowthPct, numbers?.Eps, numbers?.Bvps, stock.Currency == Dollar)).Where(x => x.Value > 0).ToList();
        var shown = values.FirstOrDefault();
        stock.Valuation ??= new StockValuation();
        stock.Valuation.PegValue = values.FirstOrDefault(x => x.Method == FairMethod.Peg)?.Value;
        stock.Valuation.GrahamValue = values.FirstOrDefault(x => x.Method == FairMethod.Graham)?.Value;
        (stock.Valuation.Method, stock.Valuation.Value, stock.Valuation.GapPct, stock.Valuation.ComputedAt) = (shown?.Method, shown?.Value, shown?.GapPct, now);
    }

    /// <summary>Levels come from a full session only; without one the last known levels stay.</summary>
    public static void UpdateLevels(Stock stock)
    {
        if (stock.Quote is not { } quote || PivotLevels.Calculate(quote.High, quote.Low, quote.Price) is not { } levels) return;
        stock.Levels ??= new StockLevels();
        (stock.Levels.S2, stock.Levels.S1, stock.Levels.Pivot, stock.Levels.R1, stock.Levels.R2) = (levels.S2, levels.S1, levels.Pivot, levels.R1, levels.R2);
        stock.Levels.AsOf = quote.AsOf;
    }

    /// <summary>From our own earnings and book value when we have them; a source's ratio is kept only when we do not.</summary>
    private static void UpdateRatios(StockFundamentals numbers, decimal? price)
    {
        if (numbers.Eps is not null) numbers.Pe = Ratio(price, numbers.Eps);
        if (numbers.Bvps is not null) numbers.Pb = Ratio(price, numbers.Bvps);
        numbers.Peg = Ratio(numbers.Pe, numbers.EarningsGrowthPct);
    }

    private static decimal? Ratio(decimal? value, decimal? by) =>
        value > 0 && by > 0 && value / by <= LargestRatio ? decimal.Round(value.Value / by.Value, 4) : null;
}
