namespace Meezan.Application.Common.Models;

/// <summary>Scores out of 100, as the source publishes them.</summary>
public sealed record FundScores(double? Performance, double? Risk, double? Cost, double? Stability, double? Total, double? Cagr, double? Sharpe);
