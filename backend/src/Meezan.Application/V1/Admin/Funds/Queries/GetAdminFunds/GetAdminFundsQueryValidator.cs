using FluentValidation;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetAdminFunds;

public sealed class GetAdminFundsQueryValidator : AbstractValidator<GetAdminFundsQuery>
{
    public GetAdminFundsQueryValidator()
    {
        RuleFor(x => x.Q).MaximumLength(60).WithMessage(_ => Messages.SearchRule);
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
