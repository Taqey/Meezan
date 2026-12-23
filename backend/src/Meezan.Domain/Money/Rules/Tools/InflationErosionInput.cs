namespace Meezan.Domain.Money.Rules.Tools;

public sealed record InflationErosionInput(double Amount, double Inflation, double Years);
