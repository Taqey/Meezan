namespace Meezan.Domain.Money.Rules;

/// <param name="IsEstimate">Half of the income until there is about a month of records.</param>
public sealed record UsualEssentialsResult(decimal Amount, bool IsEstimate);
