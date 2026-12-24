using Meezan.Domain.Enums.Money;
using Meezan.Domain.ValueObjects;

namespace Meezan.Domain.Services.MoneyFacts;

/// <param name="ReservedFrom">First month AlreadyReserved counts from: each later month adds its reserve.</param>
public sealed record CommitmentFact(
    long Id,
    CommitmentType Type,
    string? Name,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    bool DueDayKnown,
    decimal AlreadyReserved,
    DateOnly ReservedFrom,
    int? PaymentsLeft = null,
    int? PaymentsTotal = null,
    decimal? YearlyRate = null,
    decimal? CashPrice = null,
    GameyaTerms? Gameya = null,
    DateOnly? PayoutReceivedOn = null);
