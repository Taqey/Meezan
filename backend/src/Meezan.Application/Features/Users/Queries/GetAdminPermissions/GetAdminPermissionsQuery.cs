using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Queries.GetAdminPermissions;

public sealed record GetAdminPermissionsQuery : IRequest<ApiResponse<AdminPermissionsDto>>;
