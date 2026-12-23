using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Validation;

public sealed class ExpenseBodyValidator : AbstractValidator<ExpenseBody>
{
    public ExpenseBodyValidator(TimeProvider time)
    {
        RuleFor(x => x.ClientId).IsClientId();
        RuleFor(x => x.Amount).IsAmount();
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage(_ => Messages.CategoryUnknown);
        RuleFor(x => x.On).IsPastDay(time);
        RuleFor(x => x.Note).MaximumLength(200).WithMessage(_ => Messages.NoteRule);
    }
}
