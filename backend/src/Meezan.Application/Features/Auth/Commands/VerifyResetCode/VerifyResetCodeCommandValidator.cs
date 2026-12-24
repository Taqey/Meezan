using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.VerifyResetCode;

public sealed class VerifyResetCodeCommandValidator : AbstractValidator<VerifyResetCodeCommand>
{
    public VerifyResetCodeCommandValidator()
    {
        RuleFor(x => x.Body.Email).IsEmail();
        RuleFor(x => x.Body.Code).IsPresent();
    }
}
