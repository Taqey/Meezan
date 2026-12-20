using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.DisableTwoFactor;

public sealed record DisableTwoFactorCommand(string? Password, string? Code)
    : IRequest<AuthActionResult<TwoFactorToggleResponseDto>>;
