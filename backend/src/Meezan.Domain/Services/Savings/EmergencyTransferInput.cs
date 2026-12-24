using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

/// <param name="Income">What arrived this month and stayed, without what was left from the month before.</param>
/// <param name="Essentials">Of the usual month.</param>
/// <param name="IsEstimate">Not recorded yet: half of what arrived stands in for the essentials.</param>
/// <param name="Saved">Now, with what moved this month in it.</param>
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
    double TopDebtRate);
