namespace Meezan.Domain.Services.DecisionTools;

/// <param name="ExtrasLeft">What is left of this month's extras and is not reserved.</param>
/// <param name="FreeSavings">Savings above the emergency fund's target.</param>
public sealed record CanAffordInput(double Price, double MonthlyIncome, double MonthlySurplus, double ExtrasLeft, double FreeSavings);
