using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Savings.Commands.TransferToEmergency;

public sealed class TransferToEmergencyCommandValidator : AbstractValidator<TransferToEmergencyCommand>
{
    public TransferToEmergencyCommandValidator() => RuleFor(x => x.Body.Amount).IsAmount();
}
