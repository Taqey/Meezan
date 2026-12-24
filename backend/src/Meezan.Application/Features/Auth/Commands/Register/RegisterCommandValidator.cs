using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Auth.Common.Validation;

namespace Meezan.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.Email).IsEmail();
        RuleFor(x => x.Body.Password).IsNewPassword();
        RuleFor(x => x.Body.FirstName).IsName();
        RuleFor(x => x.Body.LastName).IsName();
        RuleFor(x => x.Body.BirthYear).IsBirthYear(time);
        RuleFor(x => x.Body.Gender).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.IncomeKinds).IsIncomeKinds();
        RuleFor(x => x.Body.Dependants).IsDependants();
        RuleFor(x => x.Body.Lang).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
    }
}
