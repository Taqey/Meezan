using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string? RefreshToken)
    : IRequest<AuthActionResult<AuthSessionResultDto>>;
