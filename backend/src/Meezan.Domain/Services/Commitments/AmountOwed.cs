using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Commitments;

/// <summary>Real debt only. A dated expense is not one, and a gam'eya becomes one after its payout is received.</summary>
public static class AmountOwed
{
    /// <param name="withinMonths">Only what falls within this many months; null for all of it.</param>
    public static decimal Calculate(CommitmentState commitment, DateOnly today, int? withinMonths = null)
    {
        var amount = commitment.Amount;
        if (IsDatedExpense(commitment.Type)) return 0;
        if (commitment.Type == CommitmentType.CreditCard)
        {
            var balance = commitment.CashPrice ?? 0;
            return withinMonths is { } limit ? Math.Min(balance, amount * limit) : balance;
        }

        if (commitment.Gameya is { } gameya)
        {
            var status = GameyaStatus.Calculate(new(today, amount, commitment.PaidReserve is not null, gameya));
            return status.PayoutReached ? amount * Math.Min(status.Left, withinMonths ?? status.Left) : 0;
        }

        var paymentsLeft = commitment.PaymentsLeft ?? 0;
        if (withinMonths is not { } months || commitment.EveryMonths == 0) return amount * paymentsLeft;
        var inTime = Math.Max(0, (int)Math.Ceiling((months - Calendar.MonthsBetween(today, commitment.NextDue) + 1) / (double)commitment.EveryMonths));
        return amount * Math.Min(paymentsLeft, inTime);
    }

    public static bool IsDatedExpense(CommitmentType type) => type >= CommitmentType.CarLicence;
}
