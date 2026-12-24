using Meezan.Domain.Common;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Commitments.Common.Helpers;

/// <summary>Months of reserve count from the start of the user's month, so every write uses that day.</summary>
public static class CommitmentWrites
{
    /// <param name="reservedSoFar">Set aside in earlier months; the rest comes from the money in hand.</param>
    /// <param name="amount">What was really paid, when it is not the usual amount.</param>
    public static CommitmentPayment Pay(Commitment commitment, decimal reservedSoFar, DateOnly monthStart, DateOnly today, DateTime now, decimal? amount = null)
    {
        commitment.Edit(commitment.ToTerms() with { AlreadyReserved = reservedSoFar }, monthStart);
        var payment = CommitmentPayment.Create(commitment, CommitmentPaymentKind.Paid, amount ?? commitment.Amount, today, now);
        commitment.MarkPaid(commitment.NextDue.AddMonths(commitment.EveryMonths), monthStart);
        return payment;
    }

    /// <summary>Said to be paid while adding it: recorded as this month's payment. The due date the user gave stays when it is already a later month.</summary>
    public static CommitmentPayment PayOnAdding(Commitment commitment, DateOnly monthStart, DateOnly today, DateTime now)
    {
        var nextDue = commitment.NextDue;
        var payment = Pay(commitment, commitment.AlreadyReserved, monthStart, today, now);
        if (commitment.EveryMonths > 0 && Calendar.MonthsBetween(today, nextDue) > 0) commitment.Edit(commitment.ToTerms() with { NextDue = nextDue }, monthStart);
        return payment;
    }
}
