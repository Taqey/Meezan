using Meezan.Application.V1.Contracts.Money;
using Meezan.Domain.Money;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.Helpers;

public static class MonthSummary
{
    /// <summary>received + extra + from savings − essentials − extras − commitments − moved = money in hand.</summary>
    public static MonthSummaryDto Of(MoneyPicture picture)
    {
        var extra = picture.Payments.Where(p => p is { Destination: PaymentDestination.Keep, Kind: PaymentKind.Bonus or PaymentKind.Other }).Sum(p => p.Amount) + picture.Facts.CarriedIn;
        var own = picture.Movements.Where(m => m.Kind != SavingsMovementKind.PaymentShare).ToList();
        return new(
            picture.Period.ToDto(),
            picture.Income - extra,
            extra,
            own.Where(m => m.InHandChange > 0).Sum(m => m.InHandChange),
            picture.EssentialsSpent,
            picture.ExtrasSpent,
            picture.CommitmentsPaid,
            -own.Where(m => m.InHandChange < 0).Sum(m => m.InHandChange),
            picture.Left,
            picture.IsClosed);
    }
}
