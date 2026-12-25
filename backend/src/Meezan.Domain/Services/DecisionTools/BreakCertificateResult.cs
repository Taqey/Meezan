namespace Meezan.Domain.Services.DecisionTools;

/// <param name="Difference">Positive when breaking is better.</param>
/// <param name="RateNeeded">The new return that makes both equal.</param>
public sealed record BreakCertificateResult(double KeepGain, double BreakGain, double Difference, double Lost, double? RateNeeded);
