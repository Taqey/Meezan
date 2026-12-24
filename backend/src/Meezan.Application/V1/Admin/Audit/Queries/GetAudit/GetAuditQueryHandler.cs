using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Audit.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Audit.Queries.GetAudit;

public sealed class GetAuditQueryHandler(IAuditReadService audit) : IRequestHandler<GetAuditQuery, ApiResponse<PageDto<AdminAuditDto>>>
{
    public async Task<ApiResponse<PageDto<AdminAuditDto>>> Handle(GetAuditQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<AdminAuditDto>>.Success(await audit.GetAsync(request.Entity, request.Id, request.Page, request.PageSize, cancellationToken), Messages.Done);
}
