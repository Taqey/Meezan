namespace Meezan.Domain.Money.Rules;

public sealed record SavedAmount(SavingsKind Kind, decimal Amount, bool IsMoneyMarket = false);
