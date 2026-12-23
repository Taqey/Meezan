using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Assistant.Commands.UpdatePlan;

public sealed class UpdatePlanCommandValidator : AbstractValidator<UpdatePlanCommand>
{
    public UpdatePlanCommandValidator()
    {
        RuleFor(x => x.Body.Monthly).IsAmountOrZero();
        RuleFor(x => x.Body.LumpSum).IsAmountOrZero();
        RuleFor(x => x.Body.Way).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
    }
}
