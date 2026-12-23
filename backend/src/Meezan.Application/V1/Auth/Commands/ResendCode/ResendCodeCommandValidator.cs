using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Auth.Commands.ResendCode;

public sealed class ResendCodeCommandValidator : AbstractValidator<ResendCodeCommand>
{
    public ResendCodeCommandValidator() => RuleFor(x => x.Email).IsEmail();
}
