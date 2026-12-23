using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Auth.Commands.VerifyResetCode;

public sealed class VerifyResetCodeCommandValidator : AbstractValidator<VerifyResetCodeCommand>
{
    public VerifyResetCodeCommandValidator()
    {
        RuleFor(x => x.Body.Email).IsEmail();
        RuleFor(x => x.Body.Code).IsPresent();
    }
}
