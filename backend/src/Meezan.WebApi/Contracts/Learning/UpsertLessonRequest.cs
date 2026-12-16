namespace Meezan.WebApi.Contracts.Learning;

public sealed record UpsertLessonRequest(
    string Slug,
    string TrackKey,
    string TrackTitleAr,
    int TrackOrder,
    int LessonOrder,
    string TitleAr,
    string SummaryAr,
    string ContentMarkdown,
    string? VisualKey,
    string? QuizJson,
    string? ActionRoute,
    string? ActionLabelAr,
    bool IsPublished = true);
