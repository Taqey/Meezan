namespace Meezan.Domain.Money.Rules.Tools;

public sealed record BreakCertificateInput(double Amount, double Rate, int MonthsLeft, double PenaltyPercent, double NewRate);
