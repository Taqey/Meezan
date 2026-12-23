using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Admin.Sync.Queries.GetSyncRuns;

public sealed class GetSyncRunsQueryValidator : AbstractValidator<GetSyncRunsQuery>
{
    public GetSyncRunsQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
