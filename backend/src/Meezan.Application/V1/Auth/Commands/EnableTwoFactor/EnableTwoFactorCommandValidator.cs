using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Auth.Commands.EnableTwoFactor;

public sealed class EnableTwoFactorCommandValidator : AbstractValidator<EnableTwoFactorCommand>
{
    public EnableTwoFactorCommandValidator() => RuleFor(x => x.Code).IsPresent();
}
