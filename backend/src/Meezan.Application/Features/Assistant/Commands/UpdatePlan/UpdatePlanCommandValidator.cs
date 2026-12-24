using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Assistant.Commands.UpdatePlan;

public sealed class UpdatePlanCommandValidator : AbstractValidator<UpdatePlanCommand>
{
    public UpdatePlanCommandValidator()
    {
        RuleFor(x => x.Body.Monthly).IsAmountOrZero();
        RuleFor(x => x.Body.LumpSum).IsAmountOrZero();
        RuleFor(x => x.Body.Way).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
    }
}
