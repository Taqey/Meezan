using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.DisableTwoFactor;

public sealed class DisableTwoFactorCommandValidator : AbstractValidator<DisableTwoFactorCommand>
{
    public DisableTwoFactorCommandValidator()
    {
        RuleFor(x => x.Password).IsPresent();
        RuleFor(x => x.Code).IsPresent();
    }
}
