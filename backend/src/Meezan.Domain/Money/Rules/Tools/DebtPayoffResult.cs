namespace Meezan.Domain.Money.Rules.Tools;

public sealed record DebtPayoffResult(bool NeverEnds, double MonthlyInterest, int? Months = null, double? Interest = null, int? MonthsWithExtra = null, double? InterestSaved = null);
