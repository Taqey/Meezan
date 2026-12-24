using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Body.Email).IsEmail();
        RuleFor(x => x.Body.Password).IsPresent();
    }
}
