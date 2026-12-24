using Meezan.Domain.Common;
using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

/// <summary>Nothing is guessed: a missing number is named and the amount stays 0.</summary>
public static class Purification
{
    public static PurificationResult Calculate(PurificationInput input)
    {
        string[] missing = [.. Needs(input).Where(need => need.Value is null).Select(need => need.Name)];
        return new(missing.Length > 0 ? 0 : Rounding.Money(Amount(input)), missing);
    }

    private static decimal Amount(PurificationInput input)
    {
        if (input.Method == PurificationMethod.Aaoifi) return input.Shares!.Value * input.ProhibitedPerShare!.Value * Math.Min(365, input.DaysHeld!.Value) / 365;
        var gain = input.Method == PurificationMethod.Musaffa ? 0 : Math.Max(0, input.CapitalGain!.Value);
        return input.Rate!.Value / 100 * (input.Dividends!.Value + gain);
    }

    private static (string Name, decimal? Value)[] Needs(PurificationInput input) => input.Method switch
    {
        PurificationMethod.Musaffa => [("rate", input.Rate), ("dividends", input.Dividends)],
        PurificationMethod.Aaoifi => [("shares", input.Shares), ("daysHeld", input.DaysHeld), ("prohibitedPerShare", input.ProhibitedPerShare)],
        _ => [("rate", input.Rate), ("dividends", input.Dividends), ("capitalGain", input.CapitalGain)],
    };
}
