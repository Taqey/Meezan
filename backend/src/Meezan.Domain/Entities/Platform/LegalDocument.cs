using Meezan.Domain.Enums.Platform;

namespace Meezan.Domain.Entities.Platform;

/// <summary>A published version never changes; a new text is a new version.</summary>
public sealed class LegalDocument
{
    public int Id { get; init; }
    public LegalKind Kind { get; init; }
    public int Version { get; init; }

    /// <summary>JSON arrays of { title, body }, in the shape the API returns.</summary>
    public required string SectionsAr { get; init; }
    public required string SectionsEn { get; init; }
    public bool IsDraft { get; set; }
    public DateTime PublishedAt { get; init; }
}
