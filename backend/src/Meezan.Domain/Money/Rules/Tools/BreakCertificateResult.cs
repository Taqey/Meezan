namespace Meezan.Domain.Money.Rules.Tools;

/// <param name="Difference">Positive when breaking is better.</param>
public sealed record BreakCertificateResult(double KeepGain, double BreakGain, double Difference);
