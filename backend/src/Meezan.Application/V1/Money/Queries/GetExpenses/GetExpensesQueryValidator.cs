using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Money.Queries.GetExpenses;

public sealed class GetExpensesQueryValidator : AbstractValidator<GetExpensesQuery>
{
    public GetExpensesQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
        RuleFor(x => x).Must(x => x.From is null || x.To is null || x.From <= x.To).WithMessage(_ => Messages.RangeRule);
    }
}
