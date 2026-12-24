using Meezan.Domain.Services.Commitments;

namespace Meezan.Domain.Services.Budget;

/// <param name="Income">Of the running period.</param>
/// <param name="UsualSurplus">Surplus of the usual month, negative for a shortfall.</param>
/// <param name="Due">The nearest unpaid payment.</param>
/// <param name="TopDebt">The debt with the highest rate.</param>
public sealed record NextStepInput(
    DateOnly Today,
    bool SetupDone,
    decimal Income,
    decimal UsualSurplus,
    decimal InHand,
    decimal ExtrasSpent,
    decimal ExtrasLimit,
    decimal SavingsExpected,
    decimal SavingsTarget,
    decimal EmergencyTransfer,
    bool MovedThisPeriod,
    bool PlanDone,
    DuePayment? Due = null,
    CostlyDebt? TopDebt = null);
