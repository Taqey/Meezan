namespace Meezan.Application.Common.Models;

public sealed record LessonQuestionLine(string TextAr, string? TextEn, IReadOnlyList<string> OptionsAr, IReadOnlyList<string> OptionsEn, int CorrectOption);
