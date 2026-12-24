using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Expenses;

public static class StatsAverage
{
    /// <summary>Empty periods and the one still running are left out.</summary>
    public static decimal Calculate(IEnumerable<PeriodTotal> periods)
    {
        var counted = periods.Where(p => p is { IsComplete: true, Total: > 0 }).Select(p => p.Total).ToList();
        return counted.Count == 0 ? 0 : Rounding.Money(counted.Average());
    }
}
