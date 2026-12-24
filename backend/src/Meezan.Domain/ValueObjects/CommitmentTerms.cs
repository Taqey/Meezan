using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.ValueObjects;

/// <summary>Everything the user can edit on a commitment.</summary>
public sealed record CommitmentTerms(
    CommitmentType Type,
    string? Name,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    bool DueDayKnown,
    int? PaymentsLeft,
    int? PaymentsTotal,
    decimal? YearlyRatePct,
    decimal? CashPrice,
    decimal AlreadyReserved,
    GameyaTerms? Gameya);
