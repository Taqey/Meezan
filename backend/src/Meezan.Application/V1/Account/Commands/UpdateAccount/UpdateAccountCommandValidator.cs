using FluentValidation;
using Meezan.Application.V1.Auth.Validation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Account.Commands.UpdateAccount;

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
