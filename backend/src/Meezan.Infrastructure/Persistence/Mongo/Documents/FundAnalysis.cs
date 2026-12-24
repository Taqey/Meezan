namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>Scores out of 100, as the source publishes them.</summary>
public sealed class FundAnalysis
{
    public double? Performance { get; init; }
    public double? Risk { get; init; }
    public double? Cost { get; init; }
    public double? Stability { get; init; }
    public double? Total { get; init; }
    public double? Cagr { get; init; }
    public double? Sharpe { get; init; }
}
