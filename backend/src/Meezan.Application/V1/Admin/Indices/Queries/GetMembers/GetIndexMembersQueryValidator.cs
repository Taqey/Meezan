using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Admin.Indices.Queries.GetMembers;

public sealed class GetIndexMembersQueryValidator : AbstractValidator<GetIndexMembersQuery>
{
    public GetIndexMembersQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
