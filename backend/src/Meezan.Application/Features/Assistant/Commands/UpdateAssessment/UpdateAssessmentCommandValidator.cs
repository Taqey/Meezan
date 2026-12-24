using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Assistant.Common.Helpers;

namespace Meezan.Application.Features.Assistant.Commands.UpdateAssessment;

public sealed class UpdateAssessmentCommandValidator : AbstractValidator<UpdateAssessmentCommand>
{
    public UpdateAssessmentCommandValidator() =>
        RuleFor(x => x.Answers).Must(a => a is { Count: > 0 } && a.All(x => Assessments.IsAllowed(x.Key, x.Value))).WithMessage(_ => Messages.AnswersRule);
}
