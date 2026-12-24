using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Validation;

namespace Meezan.Application.Features.Users.Commands.UpdateAccount;

public sealed class UpdateAccountCommandValidator : AbstractValidator<UpdateAccountCommand>
{
    public UpdateAccountCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.FirstName).IsName();
        RuleFor(x => x.Body.LastName).IsName();
        RuleFor(x => x.Body.BirthYear).IsBirthYear(time);
        RuleFor(x => x.Body.Gender).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.IncomeKinds).IsIncomeKinds();
        RuleFor(x => x.Body.Dependants).IsDependants();
    }
}
