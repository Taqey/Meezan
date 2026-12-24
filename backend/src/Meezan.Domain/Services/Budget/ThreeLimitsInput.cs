namespace Meezan.Domain.Services.Budget;

/// <param name="Share">The part of a normal month the first period covers, otherwise 1.</param>
public sealed record ThreeLimitsInput(decimal Income, decimal PlannedEssentials, decimal EssentialsSpent, decimal ExtrasSpent, decimal MonthlyReserve, decimal Share = 1);
