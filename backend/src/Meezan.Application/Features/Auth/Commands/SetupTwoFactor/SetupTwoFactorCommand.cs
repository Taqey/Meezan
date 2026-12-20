using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.SetupTwoFactor;

public sealed record SetupTwoFactorCommand()
    : IRequest<AuthActionResult<TwoFactorSetupResultDto>>;
