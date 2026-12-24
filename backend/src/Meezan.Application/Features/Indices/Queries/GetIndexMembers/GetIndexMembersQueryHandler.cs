using MediatR;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Indices.Queries.GetIndexMembers;

public sealed class GetIndexMembersQueryHandler(IIndexAdminReadService indices) : IRequestHandler<GetIndexMembersQuery, ApiResponse<PageDto<AdminIndexMemberDto>>>
{
    public async Task<ApiResponse<PageDto<AdminIndexMemberDto>>> Handle(GetIndexMembersQuery request, CancellationToken cancellationToken) =>
        await indices.GetMembersAsync(request.Code, request.Page, request.PageSize, cancellationToken) is { } page
            ? ApiResponse<PageDto<AdminIndexMemberDto>>.Success(page, Messages.Done)
            : ApiResponse<PageDto<AdminIndexMemberDto>>.NotFound(AdminMessages.IndexUnknown);
}
