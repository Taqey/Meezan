using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Indices.Queries.GetIndexMembers;

public sealed class GetIndexMembersQueryValidator : AbstractValidator<GetIndexMembersQuery>
{
    public GetIndexMembersQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
