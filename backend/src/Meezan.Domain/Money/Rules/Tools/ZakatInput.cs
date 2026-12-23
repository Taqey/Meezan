namespace Meezan.Domain.Money.Rules.Tools;

/// <param name="Gold21Price">Price of a gram of 21k gold.</param>
public sealed record ZakatInput(decimal Savings, decimal Gold21Price, DebtDeduction Deduct, decimal DebtThisYear, decimal DebtAll);
