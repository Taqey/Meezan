namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>One instrument in one year, days in order.</summary>
public sealed class PriceSeriesDocument
{
    /// <summary>kind:code:year</summary>
    public required string Id { get; init; }
    public required string Kind { get; init; }
    public required string Code { get; init; }
    public int Year { get; init; }
    public List<PriceDay> Days { get; init; } = [];
}
