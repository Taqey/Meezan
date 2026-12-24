using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.TwoFactorLogin;

public sealed class TwoFactorLoginCommandValidator : AbstractValidator<TwoFactorLoginCommand>
{
    public TwoFactorLoginCommandValidator()
    {
        RuleFor(x => x.Body.ChallengeToken).IsPresent();
        RuleFor(x => x.Body.Code).IsPresent();
    }
}
