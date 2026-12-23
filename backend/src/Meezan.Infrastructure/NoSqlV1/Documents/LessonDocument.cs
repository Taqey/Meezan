namespace Meezan.Infrastructure.NoSqlV1.Documents;

public sealed class LessonDocument
{
    /// <summary>The slug.</summary>
    public required string Id { get; init; }
    public required string Track { get; init; }
    public int SortOrder { get; init; }
    public required string TitleAr { get; init; }
    public string? TitleEn { get; init; }
    public required string BodyAr { get; init; }
    public string? BodyEn { get; init; }
    public List<LessonQuestion> Quiz { get; init; } = [];
    public bool IsPublished { get; init; }
    public DateTime UpdatedAt { get; init; }
}
