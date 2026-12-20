using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyTwoFactorLogin;

public sealed record VerifyTwoFactorLoginCommand(
    string? ChallengeToken,
    string? Code,
    string? Method) : IRequest<AuthActionResult<AuthSessionResultDto>>;
