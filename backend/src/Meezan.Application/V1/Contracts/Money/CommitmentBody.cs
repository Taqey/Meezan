using Meezan.Domain.Money;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record CommitmentBody(
    CommitmentType Type,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    bool DueDayKnown,
    decimal AlreadyReserved,
    string? Name = null,
    int? PaymentsLeft = null,
    decimal? YearlyRate = null,
    decimal? CashPrice = null,
    int? PaymentsTotal = null,
    bool? PaidThisMonth = null,
    GameyaBody? Gameya = null);
