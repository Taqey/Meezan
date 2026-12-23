namespace Meezan.Domain.Money.Rules.Tools;

/// <param name="ExtraCost">Negative when paying over time is cheaper than cash.</param>
public sealed record CashOrInstallmentResult(double TotalPaid, double ExtraCost, double YearlyRate);
