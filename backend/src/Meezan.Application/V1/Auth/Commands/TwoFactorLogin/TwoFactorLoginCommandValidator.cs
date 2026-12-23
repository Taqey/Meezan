using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Auth.Commands.TwoFactorLogin;

public sealed class TwoFactorLoginCommandValidator : AbstractValidator<TwoFactorLoginCommand>
{
    public TwoFactorLoginCommandValidator()
    {
        RuleFor(x => x.Body.ChallengeToken).IsPresent();
        RuleFor(x => x.Body.Code).IsPresent();
    }
}
