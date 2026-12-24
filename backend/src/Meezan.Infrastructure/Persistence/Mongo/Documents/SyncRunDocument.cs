namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

/// <summary>One import. Deleted after 90 days.</summary>
public sealed class SyncRunDocument
{
    public const string Updated = "updated";
    public const string Skipped = "skipped";

    public required string Id { get; init; }
    public required string Source { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime FinishedAt { get; init; }
    public bool Succeeded { get; init; } = true;
    public Dictionary<string, int> Counts { get; init; } = [];

    /// <summary>What was refused or corrected on the way in, and why.</summary>
    public List<string> Rejected { get; init; } = [];
}
