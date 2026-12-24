using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.DataSources.Queries.GetSyncRuns;

public sealed class GetSyncRunsQueryValidator : AbstractValidator<GetSyncRunsQuery>
{
    public GetSyncRunsQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
