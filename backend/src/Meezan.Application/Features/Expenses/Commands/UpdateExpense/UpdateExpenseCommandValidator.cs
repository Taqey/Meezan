using FluentValidation;
using Meezan.Application.Features.Expenses.Common.Validation;

namespace Meezan.Application.Features.Expenses.Commands.UpdateExpense;

public sealed class UpdateExpenseCommandValidator : AbstractValidator<UpdateExpenseCommand>
{
    public UpdateExpenseCommandValidator(TimeProvider time) => RuleFor(x => x.Body).SetValidator(new ExpenseBodyValidator(time));
}
