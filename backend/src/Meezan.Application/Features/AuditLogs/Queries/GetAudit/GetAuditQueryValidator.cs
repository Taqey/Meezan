using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.AuditLogs.Queries.GetAudit;

public sealed class GetAuditQueryValidator : AbstractValidator<GetAuditQuery>
{
    public GetAuditQueryValidator()
    {
        RuleFor(x => x.Entity).NotEmpty().WithMessage(_ => Messages.AuditRule);
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
