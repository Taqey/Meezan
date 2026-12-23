using FluentValidation;
using Meezan.Application.V1.Money.Validation;

namespace Meezan.Application.V1.Money.Commands.UpdateExpense;

public sealed class UpdateExpenseCommandValidator : AbstractValidator<UpdateExpenseCommand>
{
    public UpdateExpenseCommandValidator(TimeProvider time) => RuleFor(x => x.Body).SetValidator(new ExpenseBodyValidator(time));
}
