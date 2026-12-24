namespace Meezan.Domain.Services.DecisionTools;

public sealed record FinancialIndependenceResult(double YearlySpending, double Target, double ReachedPercent);
