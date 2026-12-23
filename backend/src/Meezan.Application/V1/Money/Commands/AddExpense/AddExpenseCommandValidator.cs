using FluentValidation;
using Meezan.Application.V1.Money.Validation;

namespace Meezan.Application.V1.Money.Commands.AddExpense;

public sealed class AddExpenseCommandValidator : AbstractValidator<AddExpenseCommand>
{
    public AddExpenseCommandValidator(TimeProvider time) => RuleFor(x => x.Body).SetValidator(new ExpenseBodyValidator(time));
}
