using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

/// <param name="Income">What arrived this month and stayed, without what was left from the month before.</param>
/// <param name="Essentials">Of the usual month.</param>
/// <param name="IsEstimate">Neither told nor recorded: half of what arrived stands in for the essentials.</param>
/// <param name="Saved">The fund now, after what moved to it and what was taken from it this month.</param>
public sealed record EmergencyTransferInput(
    IReadOnlyCollection<IncomeKind> IncomeKinds,
    decimal Income,
    decimal CarriedOver,
    decimal UsualIncome,
    decimal Essentials,
    bool IsEstimate,
    decimal MonthlyReserve,
    decimal MonthlyNeed,
    decimal Target,
    decimal Saved,
    decimal Moved,
    decimal Taken,
    double TopDebtRate);
