using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.DecisionTools;

public sealed record CanAffordResult(CanAffordVerdict Verdict, double? WorkDays = null, double? IncomePercent = null, double? LeftAfter = null, int? Months = null);
