namespace Meezan.Application.Common.Interfaces.Queries.Learning;

public sealed class LearningLessonDto
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string TrackKey { get; set; } = string.Empty;
    public string TrackTitleAr { get; set; } = string.Empty;
    public int TrackOrder { get; set; }
    public int LessonOrder { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string SummaryAr { get; set; } = string.Empty;
    public string ContentMarkdown { get; set; } = string.Empty;
    public string? VisualKey { get; set; }
    public string? QuizJson { get; set; }
    public string? ActionRoute { get; set; }
    public string? ActionLabelAr { get; set; }
    public bool IsPublished { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public interface ILearningReadQuery
{
    Task<IReadOnlyList<LearningLessonDto>> GetPublishedAsync(CancellationToken ct = default);
    Task<LearningLessonDto?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<LearningLessonDto>> GetAllAdminAsync(CancellationToken ct = default);
}
