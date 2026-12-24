using Meezan.Domain.Enums.Money;
using Meezan.Domain.ValueObjects;

namespace Meezan.Domain.Services.Commitments;

/// <summary>What the reserve and debt rules need to know about one commitment.</summary>
/// <param name="EveryMonths">0 for something that happens once.</param>
/// <param name="PaidReserve">Present once this month is paid: the reserve the commitment had then.</param>
/// <param name="CashPrice">For a credit card this is the balance.</param>
public sealed record CommitmentState(
    CommitmentType Type,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    decimal ReservedSoFar = 0,
    int? PaymentsLeft = null,
    decimal? PaidReserve = null,
    decimal? CashPrice = null,
    GameyaTerms? Gameya = null);
