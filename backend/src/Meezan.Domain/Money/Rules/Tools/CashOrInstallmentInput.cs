namespace Meezan.Domain.Money.Rules.Tools;

public sealed record CashOrInstallmentInput(double Price, double Down, double Payment, int Months);
