using MediatR;

namespace Meezan.Application.Features.Auth.Commands.Logout;

public sealed record LogoutCommand(string? RefreshToken) : IRequest;
