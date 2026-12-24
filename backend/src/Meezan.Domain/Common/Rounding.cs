namespace Meezan.Domain.Common;

/// <summary>Half away from zero, like the app, so both sides show the same number.</summary>
public static class Rounding
{
    /// <summary>To the piaster.</summary>
    public static decimal Money(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    public static double Money(double value) => HalfUp(value * 100) / 100;

    public static decimal To50(decimal value) => decimal.Round(value / 50, 0, MidpointRounding.AwayFromZero) * 50;

    public static decimal DownTo50(decimal value) => Math.Floor(value / 50) * 50;

    /// <summary>To a whole number, the way JavaScript rounds.</summary>
    public static double HalfUp(double value) => Math.Floor(value + 0.5);
}
