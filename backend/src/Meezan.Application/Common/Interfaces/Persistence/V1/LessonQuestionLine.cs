namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public sealed record LessonQuestionLine(string TextAr, string? TextEn, IReadOnlyList<string> OptionsAr, IReadOnlyList<string> OptionsEn, int CorrectOption);
