using Meezan.Domain.Common;
using Meezan.Domain.ValueObjects;

namespace Meezan.Domain.Services.Commitments;

/// <summary>Everything follows from the start, the instalment, the payout and its month.</summary>
public static class GameyaStatus
{
    public static GameyaStatusResult Calculate(GameyaStatusInput input)
    {
        var (today, amount, paidThisMonth, gameya) = input;
        var total = Total(gameya, amount);
        var endMonth = EndMonth(gameya, amount);
        var elapsed = Calendar.MonthsBetween(gameya.StartMonth, today);
        var paid = Math.Min(total, Math.Max(0, elapsed) + (paidThisMonth && elapsed >= 0 ? 1 : 0));
        var owedAfterPayout = Math.Max(0, Calendar.MonthsBetween(gameya.PayoutMonth, endMonth)) * amount;
        return new(total, paid, total - paid, endMonth, owedAfterPayout, Calendar.MonthsBetween(gameya.PayoutMonth, today) >= 0);
    }

    public static bool IsRunning(GameyaTerms gameya, decimal amount, DateOnly today) =>
        Calendar.MonthsBetween(gameya.StartMonth, today) >= 0 && Calendar.MonthsBetween(today, EndMonth(gameya, amount)) >= 0;

    private static int Total(GameyaTerms gameya, decimal amount) =>
        Math.Max(1, (int)decimal.Round(gameya.Payout / Math.Max(1, amount), MidpointRounding.AwayFromZero));

    private static DateOnly EndMonth(GameyaTerms gameya, decimal amount) => gameya.StartMonth.AddMonths(Total(gameya, amount) - 1);
}
