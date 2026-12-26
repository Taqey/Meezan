using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Queries.GetAdminUser;
using Meezan.Application.Features.Users.Queries.GetAdminUsers;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IUserAdminReadService
{
    Task<PageDto<AdminUserRowDto>> GetUsersAsync(
        string? q,
        string? role,
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<AdminUserDetailDto?> GetUserAsync(string id, CancellationToken cancellationToken = default);
}
