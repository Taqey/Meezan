using FluentValidation;
using Meezan.Application.V1.Assistant.Helpers;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Assistant.Commands.UpdateAssessment;

public sealed class UpdateAssessmentCommandValidator : AbstractValidator<UpdateAssessmentCommand>
{
    public UpdateAssessmentCommandValidator() =>
        RuleFor(x => x.Answers).Must(a => a is { Count: > 0 } && a.All(x => Assessments.IsAllowed(x.Key, x.Value))).WithMessage(_ => Messages.AnswersRule);
}
