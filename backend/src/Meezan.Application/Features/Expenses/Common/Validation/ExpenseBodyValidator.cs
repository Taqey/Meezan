using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Application.Features.Expenses.Common.Validation;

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
