namespace Meezan.Domain.Services.Assistant;

/// <param name="DebtPayments">Monthly payments of real debts, not dated expenses.</param>
public sealed record HealthScoreInput(
    decimal Saved,
    decimal Target,
    decimal DebtPayments,
    decimal UsualIncome,
    decimal UsualSurplus,
    decimal ExtrasSpent,
    decimal ExtrasLimit);
