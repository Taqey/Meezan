using Meezan.Domain.Entities.Money;
using Meezan.Domain.ValueObjects;

namespace Meezan.Application.Features.Commitments.Common.Helpers;

public static class CommitmentTermsMapping
{
    public static CommitmentTerms ToTerms(this Commitment c) => new(
        c.Type, c.Name, c.Amount, c.EveryMonths, c.NextDue, c.DueDayKnown, c.PaymentsLeft, c.PaymentsTotal, c.YearlyRatePct, c.CashPrice, c.AlreadyReserved,
        c.GameyaStartMonth is { } start ? new(start, c.GameyaPayout!.Value, c.GameyaPayoutMonth!.Value) : null);
}
