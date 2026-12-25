namespace Meezan.Domain.Services.Stocks;

/// <summary>From a rate a person reads, compounded over a year, to the weekly one × 52 that the models work in.</summary>
public static class YearlyRate
{
    public static double ToModel(double yearly) => (Math.Pow(1 + yearly, 1d / WeeklyReturns.PerYear) - 1) * WeeklyReturns.PerYear;
}
