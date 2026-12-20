using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.EnableTwoFactor;

public sealed record EnableTwoFactorCommand(string Code)
    : IRequest<AuthActionResult<TwoFactorToggleResponseDto>>;
