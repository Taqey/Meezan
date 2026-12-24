namespace Meezan.Application.Features.Lessons.Common.Dtos;

/// <summary>Everything about a lesson but its slug: what the form reads and what it sends.</summary>
public sealed record LessonBody(
    string Track, int TrackOrder, int SortOrder, string TitleAr, string BodyAr, bool IsPublished, IReadOnlyList<LessonQuestionBody> Quiz, string? TrackTitleAr = null, string? TitleEn = null,
    string? SummaryAr = null, string? BodyEn = null, string? VisualKey = null, string? ActionRoute = null, string? ActionLabelAr = null);
