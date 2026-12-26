using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Users.Queries.GetAdminUsers;

public sealed class GetAdminUsersQueryHandler(IUserAdminReadService users)
    : IRequestHandler<GetAdminUsersQuery, ApiResponse<PageDto<AdminUserRowDto>>>
{
    public async Task<ApiResponse<PageDto<AdminUserRowDto>>> Handle(GetAdminUsersQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<AdminUserRowDto>>.Success(
            await users.GetUsersAsync(request.Q, request.Role, request.Status, request.Page, request.PageSize, cancellationToken),
            Messages.Done);
}
