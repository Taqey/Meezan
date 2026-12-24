using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStocks;

public sealed class GetAdminStocksQueryValidator : AbstractValidator<GetAdminStocksQuery>
{
    public GetAdminStocksQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
        RuleFor(x => x.Q).MaximumLength(60).WithMessage(_ => Messages.InvalidRequest);
    }
}
