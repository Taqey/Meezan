using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Users.Queries.GetAdminUser;

public sealed class GetAdminUserQueryHandler(IUserAdminReadService users)
    : IRequestHandler<GetAdminUserQuery, ApiResponse<AdminUserDetailDto>>
{
    public async Task<ApiResponse<AdminUserDetailDto>> Handle(GetAdminUserQuery request, CancellationToken cancellationToken) =>
        await users.GetUserAsync(request.Id, cancellationToken) is { } user
            ? ApiResponse<AdminUserDetailDto>.Success(user, Messages.Done)
            : ApiResponse<AdminUserDetailDto>.NotFound(Messages.NotFound);
}
