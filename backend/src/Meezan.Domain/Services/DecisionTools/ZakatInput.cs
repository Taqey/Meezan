using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.DecisionTools;

/// <param name="Gold21Price">Price of a gram of 21k gold.</param>
public sealed record ZakatInput(decimal Savings, decimal Gold21Price, DebtDeduction Deduct, decimal DebtThisYear, decimal DebtAll);
