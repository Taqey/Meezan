using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetStocks;

public sealed class GetAdminStocksQueryValidator : AbstractValidator<GetAdminStocksQuery>
{
    public GetAdminStocksQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
        RuleFor(x => x.Q).MaximumLength(60).WithMessage(_ => Messages.InvalidRequest);
    }
}
