using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.AuditLogs.Queries.GetAudit;

public sealed class GetAuditQueryValidator : AbstractValidator<GetAuditQuery>
{
    public GetAuditQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
