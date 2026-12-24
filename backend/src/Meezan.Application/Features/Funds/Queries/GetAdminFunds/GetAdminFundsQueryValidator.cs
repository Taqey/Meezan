using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Funds.Queries.GetAdminFunds;

public sealed class GetAdminFundsQueryValidator : AbstractValidator<GetAdminFundsQuery>
{
    public GetAdminFundsQueryValidator()
    {
        RuleFor(x => x.Q).MaximumLength(60).WithMessage(_ => Messages.SearchRule);
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
