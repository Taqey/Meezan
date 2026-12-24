namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>A fund of the source, remembered so the check for new funds reports it once.</summary>
public sealed class SourceFundDocument
{
    /// <summary>The source's own number.</summary>
    public required string Id { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string State { get; init; }
    public string? OurCode { get; init; }

    /// <summary>The last part of its address.</summary>
    public required string Page { get; init; }
    public DateTime UpdatedAt { get; init; }
}
