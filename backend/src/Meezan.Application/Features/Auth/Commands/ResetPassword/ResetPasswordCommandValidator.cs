using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.ResetPassword;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Email).IsEmail();
        RuleFor(x => x.ResetToken).IsPresent();
        RuleFor(x => x.Password).IsNewPassword();
    }
}
