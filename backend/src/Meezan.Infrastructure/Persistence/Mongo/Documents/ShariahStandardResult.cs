namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class ShariahStandardResult
{
    /// <summary>egx33, dfm, aaoifi, sp, klsi or scholars.</summary>
    public required string Key { get; init; }

    /// <summary>pass, fail or noData.</summary>
    public required string Result { get; init; }
    public double? MaxIncome { get; init; }
    public double? MaxDebt { get; init; }
    public List<ShariahRatio> Ratios { get; init; } = [];
}
