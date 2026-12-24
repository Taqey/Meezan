namespace Meezan.Infrastructure.Persistence.Mongo.Documents;

public sealed class LessonDocument
{
    /// <summary>The slug.</summary>
    public required string Id { get; init; }
    public required string Track { get; init; }
    public string? TrackTitleAr { get; init; }
    public int TrackOrder { get; init; }
    public int SortOrder { get; init; }
    public required string TitleAr { get; init; }
    public string? TitleEn { get; init; }
    public string? SummaryAr { get; init; }

    /// <summary>Markdown.</summary>
    public required string BodyAr { get; init; }
    public string? BodyEn { get; init; }
    /// <summary>The drawing beside the text.</summary>
    public string? VisualKey { get; init; }

    /// <summary>A page that puts the lesson to use, and the words of its button.</summary>
    public string? ActionRoute { get; init; }
    public string? ActionLabelAr { get; init; }
    public List<LessonQuestion> Quiz { get; init; } = [];
    public bool IsPublished { get; init; }
    public DateTime UpdatedAt { get; init; }
}
