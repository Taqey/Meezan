namespace Meezan.Domain.Money.Rules;

/// <param name="Rate">Yearly, in percent.</param>
public sealed record CostlyDebt(string Name, double Rate);
