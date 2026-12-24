using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Commitments;

/// <summary>Everything known is set aside before any spending.</summary>
public static class CommitmentReserve
{
    /// <summary>What to set aside this month.</summary>
    public static decimal Calculate(CommitmentState commitment, DateOnly today)
    {
        if (commitment.PaidReserve is { } paid) return paid;
        if (commitment.Gameya is { } gameya) return GameyaStatus.IsRunning(gameya, commitment.Amount, today) ? commitment.Amount : 0;
        if (commitment.PaymentsLeft == 0) return 0;

        var monthsLeft = Calendar.MonthsBetween(today, commitment.NextDue);
        if (commitment.EveryMonths == 1 || commitment.Type == CommitmentType.CreditCard) return monthsLeft <= 1 ? commitment.Amount : 0;
        return Math.Max(0, Math.Ceiling((commitment.Amount - commitment.ReservedSoFar) / Math.Max(1, monthsLeft)));
    }
}
