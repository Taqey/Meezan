namespace Meezan.Domain.Services.DecisionTools;

public sealed record DebtPayoffResult(bool NeverEnds, double MonthlyInterest, int? Months = null, double? Interest = null, int? MonthsWithExtra = null, double? InterestSaved = null);
