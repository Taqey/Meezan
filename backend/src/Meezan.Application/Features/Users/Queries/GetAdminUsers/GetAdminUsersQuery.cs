using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Queries.GetAdminUsers;

public sealed record GetAdminUsersQuery(
    string? Q = null,
    string? Role = null,
    string? Status = null,
    int Page = 1,
    int PageSize = 20) : IRequest<ApiResponse<PageDto<AdminUserRowDto>>>;
