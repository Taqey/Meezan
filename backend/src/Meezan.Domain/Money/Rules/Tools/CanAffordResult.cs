namespace Meezan.Domain.Money.Rules.Tools;

public sealed record CanAffordResult(CanAffordVerdict Verdict, double? WorkDays = null, double? IncomePercent = null, double? LeftAfter = null, int? Months = null);
