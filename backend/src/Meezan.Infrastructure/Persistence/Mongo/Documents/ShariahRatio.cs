namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class ShariahRatio
{
    public required string Key { get; init; }
    public double? Value { get; init; }
    public double? Max { get; init; }

    /// <summary>pass, fail or skipped.</summary>
    public required string Outcome { get; init; }
}
