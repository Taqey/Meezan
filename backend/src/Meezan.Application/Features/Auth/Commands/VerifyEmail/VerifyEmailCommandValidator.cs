using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.VerifyEmail;

public sealed class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
{
    public VerifyEmailCommandValidator()
    {
        RuleFor(x => x.Body.Email).IsEmail();
        RuleFor(x => x.Body.Code).IsPresent();
    }
}
