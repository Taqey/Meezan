namespace Meezan.Domain.Services.DecisionTools;

public sealed record BreakCertificateInput(double Amount, double Rate, int MonthsLeft, double PenaltyPercent, double NewRate);
