namespace Meezan.Domain.Services.DecisionTools;

/// <param name="Refund">What the bank hands back when it is broken today. Banks count the penalty in different ways, so the amount is asked, not a percentage.</param>
public sealed record BreakCertificateInput(double Amount, double Rate, int MonthsLeft, double Refund, double NewRate);
