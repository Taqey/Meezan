using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Savings.Commands.SetEmergency;

public sealed class SetEmergencyCommandValidator : AbstractValidator<SetEmergencyCommand>
{
    public SetEmergencyCommandValidator() => RuleFor(x => x.Amount).IsAmountOrZero();
}
