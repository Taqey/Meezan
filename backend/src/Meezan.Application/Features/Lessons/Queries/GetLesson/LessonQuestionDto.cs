namespace Meezan.Application.Features.Lessons.Queries.GetLesson;

public sealed record LessonQuestionDto(string Text, IReadOnlyList<string> Options, int CorrectOption);
