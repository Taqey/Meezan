using FluentValidation;
using Meezan.Application.V1.Common.Validation;
using Meezan.Application.V1.Market.Validation;

namespace Meezan.Application.V1.Market.Queries.GetFunds;

public sealed class GetFundsQueryValidator : AbstractValidator<GetFundsQuery>
{
    public GetFundsQueryValidator()
    {
        RuleFor(x => x.Query.Q).IsSearch();
        RuleFor(x => x.Query.Page ?? 1).IsPage();
        RuleFor(x => x.Query.PageSize ?? 1).IsPageSize();
    }
}
