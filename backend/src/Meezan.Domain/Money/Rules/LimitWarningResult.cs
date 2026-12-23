namespace Meezan.Domain.Money.Rules;

public sealed record LimitWarningResult(LimitWarningCode Code, decimal Over, decimal SavingsExpected, decimal SavingsTarget);
