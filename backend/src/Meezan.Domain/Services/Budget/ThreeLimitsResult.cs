namespace Meezan.Domain.Services.Budget;

public sealed record ThreeLimitsResult(
    decimal Income,
    decimal EssentialsNeed,
    decimal EssentialsSpent,
    decimal ExtrasSpent,
    decimal ExtrasLimit,
    decimal SavingsExpected,
    decimal SavingsTarget);
