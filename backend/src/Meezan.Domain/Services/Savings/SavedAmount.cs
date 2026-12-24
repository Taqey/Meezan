using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.Savings;

public sealed record SavedAmount(SavingsKind Kind, decimal Amount, bool IsMoneyMarket = false);
