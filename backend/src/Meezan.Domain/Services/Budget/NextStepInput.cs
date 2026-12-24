using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Budget;

/// <param name="Income">Of the running period.</param>
/// <param name="UsualSurplus">Surplus of the usual month, negative for a shortfall.</param>
/// <param name="ToCover">What spending took from the money in hand and from the commitments.</param>
/// <param name="EmergencyTransfer">Still to move this period, as home shows it.</param>
/// <param name="HasFirstMonth">The emergency fund covers a month, so a costly debt comes before the rest of it.</param>
/// <param name="ExtraForDebt">What can go to the costly debt on top of its instalment.</param>
/// <param name="Due">The nearest unpaid payment.</param>
/// <param name="TopDebt">The debt with the highest rate.</param>
public sealed record NextStepInput(
    DateOnly Today,
    bool SetupDone,
    decimal Income,
    decimal UsualSurplus,
    decimal ToCover,
    decimal ExtrasSpent,
    decimal ExtrasLimit,
    decimal SavingsExpected,
    decimal SavingsTarget,
    decimal EmergencyTransfer,
    bool HasFirstMonth,
    decimal ExtraForDebt,
    bool PlanDone,
    DuePayment? Due = null,
    CostlyDebt? TopDebt = null);
