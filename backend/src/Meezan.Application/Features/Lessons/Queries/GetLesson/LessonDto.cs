namespace Meezan.Application.Features.Lessons.Queries.GetLesson;

/// <param name="Body">Markdown.</param>
public sealed record LessonDto(
    string Slug, string Track, string Title, string Body, IReadOnlyList<LessonQuestionDto> Quiz, string? TrackTitle = null, string? Summary = null, string? VisualKey = null, string? ActionRoute = null, string? ActionLabel = null);
