using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Users.Queries.GetAdminUsers;

public sealed class GetAdminUsersQueryValidator : AbstractValidator<GetAdminUsersQuery>
{
    public GetAdminUsersQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
