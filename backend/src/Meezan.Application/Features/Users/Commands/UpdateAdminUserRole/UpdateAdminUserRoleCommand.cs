using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Commands.UpdateAdminUserRole;

public sealed record UpdateAdminUserRoleCommand(string Id, string Role) : IRequest<ApiResponse>;
