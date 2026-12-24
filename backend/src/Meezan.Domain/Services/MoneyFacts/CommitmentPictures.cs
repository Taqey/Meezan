using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.MoneyFacts;

/// <summary>Months of reserve are counted from the start of the user's own month, because that is when the money to set aside arrives.</summary>
public static class CommitmentPictures
{
    public static CommitmentPicture Build(CommitmentFact fact, InstalmentFact? paid, bool isSetAside, DateOnly periodStart, DateOnly periodEnd, DateOnly today)
    {
        var reservedSoFar = ReservedSoFar(fact, periodStart);
        var state = State(fact) with { ReservedSoFar = reservedSoFar, PaidReserve = paid?.FromHand };
        var rate = InterestRate.EffectiveYearly(new(fact.Amount, fact.EveryMonths, fact.YearlyRate, fact.CashPrice, fact.PaymentsTotal));
        var gameya = fact.Gameya is { } terms ? GameyaStatus.Calculate(new(today, fact.Amount, paid is not null, terms)) : null;
        var isPaid = paid is not null;

        // Borrowed this month: nothing is asked for it before its own month.
        var startsLater = !isPaid && fact.NextDue >= periodEnd && Calendar.MonthsBetween(periodStart, fact.ReservedFrom) > 0;

        return new(
            fact,
            reservedSoFar,
            startsLater ? 0 : CommitmentReserve.Calculate(state, periodStart),
            paid,
            isSetAside,
            IsDueNow: !isPaid && fact.PaymentsLeft != 0 && gameya is not { Left: 0 } && Calendar.MonthsBetween(today, fact.NextDue) <= 0,
            rate,
            fact.PaymentsLeft is { } left ? EarlyPayment.Saving(new(fact.Amount, fact.EveryMonths, left, rate)) : 0,
            gameya?.OwedAfterPayout,
            gameya is { PayoutReached: true } && fact.PayoutReceivedOn is null);
    }

    /// <summary>What was set aside before this month: the stored amount plus the part of every month since.</summary>
    public static decimal ReservedSoFar(CommitmentFact fact, DateOnly periodStart)
    {
        var reserved = fact.AlreadyReserved;
        if (fact.EveryMonths == 1 || fact.Type is CommitmentType.CreditCard or CommitmentType.Gameya || fact.PaymentsLeft == 0) return reserved;

        for (var month = Calendar.FirstOfMonth(fact.ReservedFrom); month < Calendar.FirstOfMonth(periodStart); month = month.AddMonths(1))
        {
            reserved += CommitmentReserve.Calculate(State(fact) with { ReservedSoFar = reserved }, month);
        }

        return Math.Min(reserved, Math.Max(fact.Amount, fact.AlreadyReserved));
    }

    public static CommitmentState State(CommitmentFact fact) =>
        new(fact.Type, fact.Amount, fact.EveryMonths, fact.NextDue, fact.AlreadyReserved, fact.PaymentsLeft, null, fact.CashPrice, fact.Gameya);
}
