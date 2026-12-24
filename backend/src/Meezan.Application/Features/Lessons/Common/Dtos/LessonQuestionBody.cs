namespace Meezan.Application.Features.Lessons.Common.Dtos;

/// <param name="CorrectOption">Counted from 0.</param>
public sealed record LessonQuestionBody(string TextAr, IReadOnlyList<string> OptionsAr, int CorrectOption, string? TextEn = null, IReadOnlyList<string>? OptionsEn = null);
