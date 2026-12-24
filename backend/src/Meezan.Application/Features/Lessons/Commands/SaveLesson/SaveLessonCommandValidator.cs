using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Validation;
using Meezan.Application.Features.Lessons.Common.Dtos;

namespace Meezan.Application.Features.Lessons.Commands.SaveLesson;

public sealed class SaveLessonCommandValidator : AbstractValidator<SaveLessonCommand>
{
    private const int LongestBody = 60_000;
    private const int MostQuestions = 20;

    public SaveLessonCommandValidator()
    {
        RuleFor(x => x.Slug).IsSlug();
        RuleFor(x => x.Body.Track).NotEmpty().WithMessage(_ => Messages.LessonBodyRule).Matches("^[A-Za-z0-9_-]{1,60}$").WithMessage(_ => Messages.LessonBodyRule);
        RuleFor(x => x.Body.TitleAr).NotEmpty().WithMessage(_ => Messages.LessonBodyRule).MaximumLength(200).WithMessage(_ => Messages.LessonBodyRule);
        RuleFor(x => x.Body.BodyAr).NotEmpty().WithMessage(_ => Messages.LessonBodyRule).MaximumLength(LongestBody).WithMessage(_ => Messages.LessonBodyRule);
        RuleFor(x => x.Body.BodyEn).MaximumLength(LongestBody).WithMessage(_ => Messages.LessonBodyRule);
        RuleFor(x => x.Body.TitleEn).IsOptionalText(200);
        RuleFor(x => x.Body.TrackTitleAr).IsOptionalText(200);
        RuleFor(x => x.Body.SummaryAr).IsOptionalText(500);
        RuleFor(x => x.Body.VisualKey).IsOptionalText(60);
        RuleFor(x => x.Body.ActionLabelAr).IsOptionalText(100);
        RuleFor(x => x.Body.ActionRoute).Must(route => route is null || (route.StartsWith('/') && !route.StartsWith("//") && route.Length <= 200)).WithMessage(_ => Messages.LessonBodyRule);
        RuleFor(x => x.Body.TrackOrder).IsSortOrder();
        RuleFor(x => x.Body.SortOrder).IsSortOrder();
        RuleFor(x => x.Body.Quiz).Must(quiz => quiz is { Count: <= MostQuestions } && quiz.All(IsComplete)).WithMessage(_ => Messages.LessonBodyRule);
    }

    private static bool IsComplete(LessonQuestionBody question) =>
        !string.IsNullOrWhiteSpace(question.TextAr) && question.OptionsAr is { Count: >= 2 and <= 6 } options && options.All(o => !string.IsNullOrWhiteSpace(o))
        && question.CorrectOption >= 0 && question.CorrectOption < options.Count && (question.OptionsEn is null or { Count: 0 } || question.OptionsEn.Count == options.Count);
}
