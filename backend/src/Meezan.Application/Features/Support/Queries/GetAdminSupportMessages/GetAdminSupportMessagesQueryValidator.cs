using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;

public sealed class GetAdminSupportMessagesQueryValidator : AbstractValidator<GetAdminSupportMessagesQuery>
{
    public GetAdminSupportMessagesQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
