namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public sealed record LessonSaved(
    string Slug, string Track, string? TrackTitleAr, int TrackOrder, int SortOrder, string TitleAr, string? TitleEn, string? SummaryAr, string BodyAr, string? BodyEn, string? VisualKey,
    string? ActionRoute, string? ActionLabelAr, IReadOnlyList<LessonQuestionLine> Quiz, bool IsPublished, DateTime UpdatedAt) : OutboxEvent;
