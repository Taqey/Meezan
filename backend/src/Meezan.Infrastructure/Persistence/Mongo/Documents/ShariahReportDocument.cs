namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>The result of every standard for one stock on one day. A new day is a new document, so the history stays.</summary>
public sealed class ShariahReportDocument
{
    /// <summary>ticker:yyyy-MM-dd</summary>
    public required string Id { get; init; }
    public required string Ticker { get; init; }
    public DateTime On { get; init; }
    public List<ShariahStandardResult> Standards { get; init; } = [];
}
