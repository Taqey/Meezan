namespace Meezan.Domain.Money.Rules.Tools;

public sealed record TrueLoanRateInput(double Amount, double FlatRate, double Years, double FeePercent);
