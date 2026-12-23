using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Indices.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Indices.Queries.GetMembers;

public sealed class GetIndexMembersQueryHandler(IIndexAdminReadService indices) : IRequestHandler<GetIndexMembersQuery, ApiResponse<PageDto<AdminIndexMemberDto>>>
{
    public async Task<ApiResponse<PageDto<AdminIndexMemberDto>>> Handle(GetIndexMembersQuery request, CancellationToken cancellationToken) =>
        await indices.GetMembersAsync(request.Code, request.Page, request.PageSize, cancellationToken) is { } page
            ? ApiResponse<PageDto<AdminIndexMemberDto>>.Success(page, Messages.Done)
            : ApiResponse<PageDto<AdminIndexMemberDto>>.NotFound(AdminMessages.IndexUnknown);
}
