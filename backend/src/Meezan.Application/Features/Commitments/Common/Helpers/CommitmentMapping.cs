using Meezan.Application.Common.Money;
using Meezan.Application.Features.Commitments.Common.Dtos;
using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;
using Meezan.Domain.ValueObjects;

namespace Meezan.Application.Features.Commitments.Common.Helpers;

public static class CommitmentMapping
{
    public static CommitmentsDto ToCommitmentsDto(this MoneyPicture picture) => new(
        picture.MonthlyReserve,
        picture.Commitments.Sum(c => c.ReservedNow),
        [.. picture.Commitments.Select(ToDto)],
        picture.IsReady && picture.Usual.Shortfall > 0 ? picture.Usual.Shortfall : null);

    private static CommitmentDto ToDto(CommitmentPicture c) => new(
        c.Fact.Type,
        c.Fact.Amount,
        c.Fact.EveryMonths,
        c.Fact.NextDue,
        c.Fact.DueDayKnown,
        c.ReservedSoFar,
        c.Fact.Id,
        c.MonthlyReserve,
        c.ReservedSoFar,
        c.IsDueNow,
        c.IsPaid,
        c.CanReceivePayout,
        c.Fact.Name,
        c.Fact.PaymentsLeft,
        c.Fact.YearlyRate,
        c.Fact.CashPrice,
        c.Fact.PaymentsTotal,
        c.IsPaid ? true : null,
        c.Fact.Gameya is { } g ? new GameyaBody(g.StartMonth, g.Payout, g.PayoutMonth) : null,
        c.YearlyRate > 0 ? (decimal)Rounding.Money(c.YearlyRate) : null,
        c.EarlyPaymentSaving > 0 ? c.EarlyPaymentSaving : null,
        c.OwedAfterPayout);

    /// <summary>A gam'eya is monthly and has no count of its own: everything follows from its start and payout.</summary>
    public static CommitmentTerms ToTerms(this CommitmentBody body)
    {
        var isGameya = body.Type == CommitmentType.Gameya;
        return new(
            body.Type,
            body.Name,
            body.Amount,
            isGameya ? 1 : body.EveryMonths,
            body.NextDue,
            body.DueDayKnown,
            isGameya ? null : body.PaymentsLeft,
            isGameya ? null : body.PaymentsTotal,
            body.YearlyRate,
            body.CashPrice,
            isGameya ? 0 : body.AlreadyReserved,
            body.Gameya is { } g ? new(Calendar.FirstOfMonth(g.StartMonth), g.Payout, Calendar.FirstOfMonth(g.PayoutMonth)) : null);
    }
}
