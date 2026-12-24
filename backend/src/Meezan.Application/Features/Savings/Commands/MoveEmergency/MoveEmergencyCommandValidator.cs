using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Savings.Commands.MoveEmergency;

public sealed class MoveEmergencyCommandValidator : AbstractValidator<MoveEmergencyCommand>
{
    public MoveEmergencyCommandValidator()
    {
        RuleFor(x => x.Body.Way).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Amount).IsAmount();
        RuleFor(x => x.Body.SavingsId).NotNull().When(x => x.Body.Way == EmergencyMoveWay.In).WithMessage(_ => Messages.InvalidRequest);
    }
}
