using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Commitments;

/// <summary>One commitment as this month sees it.</summary>
/// <param name="MonthlyReserve">This month's part, or what the payment took from the hand once paid.</param>
/// <param name="ReservedSoFar">Set aside in earlier months.</param>
public sealed record MonthTaskInput(
    long Id,
    CommitmentType Type,
    string Name,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    bool DueDayKnown,
    decimal MonthlyReserve,
    decimal ReservedSoFar,
    bool IsFinished,
    double YearlyRate,
    bool IsSetAside,
    MonthTaskPayment? Paid = null);
