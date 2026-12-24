using FluentValidation;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Stocks.Common.Validation;

namespace Meezan.Application.Features.Stocks.Queries.GetStocks;

public sealed class GetStocksQueryValidator : AbstractValidator<GetStocksQuery>
{
    public GetStocksQueryValidator()
    {
        RuleFor(x => x.Query.Q).IsSearch();
        RuleFor(x => x.Query.Page ?? 1).IsPage();
        RuleFor(x => x.Query.PageSize ?? 1).IsPageSize();
    }
}
