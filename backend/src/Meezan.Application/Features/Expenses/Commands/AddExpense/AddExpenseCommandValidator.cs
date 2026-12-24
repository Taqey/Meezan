using FluentValidation;
using Meezan.Application.Features.Expenses.Common.Validation;

namespace Meezan.Application.Features.Expenses.Commands.AddExpense;

public sealed class AddExpenseCommandValidator : AbstractValidator<AddExpenseCommand>
{
    public AddExpenseCommandValidator(TimeProvider time) => RuleFor(x => x.Body).SetValidator(new ExpenseBodyValidator(time));
}
