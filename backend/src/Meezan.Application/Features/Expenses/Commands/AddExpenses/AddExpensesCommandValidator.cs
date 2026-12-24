using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Expenses.Common.Validation;

namespace Meezan.Application.Features.Expenses.Commands.AddExpenses;

public sealed class AddExpensesCommandValidator : AbstractValidator<AddExpensesCommand>
{
    private const int MaxRows = 200;

    public AddExpensesCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.Expenses).Must(e => e is { Count: > 0 and <= MaxRows }).WithMessage(_ => Messages.BulkRule);
        RuleFor(x => x.Body.Expenses).Must(e => e is null || e.DistinctBy(x => x.ClientId).Count() == e.Count).WithMessage(_ => Messages.ClientIdRule);
        RuleForEach(x => x.Body.Expenses).SetValidator(new ExpenseBodyValidator(time));
    }
}
