namespace Meezan.Domain.Services.Budget;

/// <param name="Surplus">Negative when fixed spending is above the income.</param>
/// <param name="Shortfall">The same gap as a positive number, otherwise 0.</param>
public sealed record UsualMonthResult(decimal ExtrasLimit, decimal Surplus, decimal Shortfall);
