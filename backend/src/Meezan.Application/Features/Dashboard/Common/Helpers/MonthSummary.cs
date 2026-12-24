using Meezan.Application.Common.Money;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Income.Common.Helpers;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Common.Helpers;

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
            -own.Where(m => m.InHandChange < 0 && m.Kind != SavingsMovementKind.Transfer).Sum(m => m.InHandChange),
            picture.MovedToEmergency,
            picture.Left,
            picture.IsClosed);
    }
}
