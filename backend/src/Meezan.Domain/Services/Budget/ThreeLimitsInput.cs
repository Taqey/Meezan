namespace Meezan.Domain.Services.Budget;

/// <summary>Only what was recorded this month, and the instalments the user told us about. No estimate takes anything.</summary>
public sealed record ThreeLimitsInput(decimal Income, decimal EssentialsSpent, decimal ExtrasSpent, decimal MonthlyReserve);
