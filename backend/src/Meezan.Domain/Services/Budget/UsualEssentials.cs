using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Budget;

/// <summary>What the user said, and it changes only when they say so. Without an answer: what they recorded, and until then half of the income, instalments included.</summary>
public static class UsualEssentials
{
    /// <summary>How far back the records count.</summary>
    public const int HistoryDays = 90;

    private const int EnoughDays = 28;
    private const int EnoughRecords = 8;
    private const decimal Far = 0.15m;

    public static UsualEssentialsResult Calculate(UsualEssentialsInput input)
    {
        decimal? spent = input.RecordedDays >= EnoughDays && input.DaysWithRecords >= EnoughRecords ? Rounding.To50(input.Recorded * 30 / input.RecordedDays) : null;
        if (input.Told is { } told) return new(told, IsEstimate: false, spent is { } real && Math.Abs(real - told) > told * Far ? real : null);
        if (spent is { } recorded) return new(recorded, IsEstimate: false);
        return new(Rounding.Money(Math.Max(0, input.UsualIncome * 0.5m - input.MonthlyReserve)), IsEstimate: true);
    }
}
