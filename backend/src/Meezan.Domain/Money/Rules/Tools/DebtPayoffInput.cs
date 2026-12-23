namespace Meezan.Domain.Money.Rules.Tools;

public sealed record DebtPayoffInput(double Balance, double YearlyRate, double Payment, double Extra);
