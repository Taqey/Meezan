namespace Meezan.Domain.Money.Rules.Tools;

public sealed record FinancialIndependenceInput(double MonthlySpending, double WithdrawalRate, double Savings);
