namespace Meezan.Application.V1.Contracts.Academy;

public sealed record LessonQuestionDto(string Text, IReadOnlyList<string> Options, int CorrectOption);
