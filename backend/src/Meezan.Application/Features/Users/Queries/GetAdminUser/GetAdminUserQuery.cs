using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Queries.GetAdminUser;

public sealed record GetAdminUserQuery(string Id) : IRequest<ApiResponse<AdminUserDetailDto>>;
