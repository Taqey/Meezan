using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.AuditLogs.Queries.GetAudit;

public sealed class GetAuditQueryHandler(IAuditReadService audit) : IRequestHandler<GetAuditQuery, ApiResponse<PageDto<AdminAuditDto>>>
{
    public async Task<ApiResponse<PageDto<AdminAuditDto>>> Handle(GetAuditQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<AdminAuditDto>>.Success(
            await audit.GetAsync(request.Entity, request.Id, request.Action, request.From, request.To, request.Page, request.PageSize, cancellationToken),
            Messages.Done);
}
