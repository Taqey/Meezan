namespace Meezan.Application.V1.Contracts.Money;

public sealed record ThreeLimitsDto(
    decimal Income,
    decimal EssentialsSpent,
    decimal ExtrasSpent,
    decimal ExtrasLimit,
    decimal SavingsExpected,
    decimal SavingsTarget);
