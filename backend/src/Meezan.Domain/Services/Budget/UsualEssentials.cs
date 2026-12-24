using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Budget;

/// <summary>Essentials are never asked for: they are what the user recorded, and until then the 50 of 50/30/20, instalments included.</summary>
public static class UsualEssentials
{
    /// <summary>How far back the records count.</summary>
    public const int HistoryDays = 90;

    private const int EnoughDays = 28;
    private const int EnoughRecords = 8;

    public static UsualEssentialsResult Calculate(UsualEssentialsInput input)
    {
        if (input.RecordedDays >= EnoughDays && input.DaysWithRecords >= EnoughRecords) return new(Rounding.To50(input.Recorded * 30 / input.RecordedDays), IsEstimate: false);
        if (input.Told is { } told) return new(told, IsEstimate: false);
        return new(Rounding.Money(Math.Max(0, input.UsualIncome * 0.5m - input.MonthlyReserve)), IsEstimate: true);
    }
}
