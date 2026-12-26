using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Users.Commands.UpdateAdminUserStatus;

public sealed record UpdateAdminUserStatusCommand(string Id, bool Suspended) : IRequest<ApiResponse>;
