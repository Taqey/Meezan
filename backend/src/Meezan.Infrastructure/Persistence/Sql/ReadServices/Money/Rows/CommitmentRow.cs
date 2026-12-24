using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class CommitmentRow
{
    public long Id { get; init; }
    public CommitmentType Type { get; init; }
    public string? Name { get; init; }
    public decimal Amount { get; init; }
    public int EveryMonths { get; init; }
    public DateOnly NextDue { get; init; }
    public bool DueDayKnown { get; init; }
    public decimal AlreadyReserved { get; init; }
    public DateOnly ReservedFrom { get; init; }
    public int? PaymentsLeft { get; init; }
    public int? PaymentsTotal { get; init; }
    public decimal? YearlyRatePct { get; init; }
    public decimal? CashPrice { get; init; }
    public DateOnly? GameyaStartMonth { get; init; }
    public decimal? GameyaPayout { get; init; }
    public DateOnly? GameyaPayoutMonth { get; init; }
    public DateOnly? PayoutReceivedOn { get; init; }

    public CommitmentFact ToFact() => new(
        Id, Type, Name, Amount, EveryMonths, NextDue, DueDayKnown, AlreadyReserved, ReservedFrom, PaymentsLeft, PaymentsTotal, YearlyRatePct, CashPrice,
        GameyaStartMonth is { } start ? new(start, GameyaPayout!.Value, GameyaPayoutMonth!.Value) : null,
        PayoutReceivedOn);
}
