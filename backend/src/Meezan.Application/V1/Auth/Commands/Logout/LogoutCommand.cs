using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Auth.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<ApiResponse>;
