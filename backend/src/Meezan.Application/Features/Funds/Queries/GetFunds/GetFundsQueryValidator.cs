using FluentValidation;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Stocks.Common.Validation;

namespace Meezan.Application.Features.Funds.Queries.GetFunds;

public sealed class GetFundsQueryValidator : AbstractValidator<GetFundsQuery>
{
    public GetFundsQueryValidator()
    {
        RuleFor(x => x.Query.Q).IsSearch();
        RuleFor(x => x.Query.Page ?? 1).IsPage();
        RuleFor(x => x.Query.PageSize ?? 1).IsPageSize();
    }
}
