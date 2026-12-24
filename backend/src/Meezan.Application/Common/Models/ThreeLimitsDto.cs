namespace Meezan.Application.Common.Models;

public sealed record ThreeLimitsDto(
    decimal Income,
    decimal EssentialsSpent,
    decimal ExtrasSpent,
    decimal ExtrasLimit,
    decimal SavingsExpected,
    decimal SavingsTarget);
