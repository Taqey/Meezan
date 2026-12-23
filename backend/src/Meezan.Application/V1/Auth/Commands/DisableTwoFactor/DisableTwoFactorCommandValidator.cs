using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Auth.Commands.DisableTwoFactor;

public sealed class DisableTwoFactorCommandValidator : AbstractValidator<DisableTwoFactorCommand>
{
    public DisableTwoFactorCommandValidator()
    {
        RuleFor(x => x.Password).IsPresent();
        RuleFor(x => x.Code).IsPresent();
    }
}
