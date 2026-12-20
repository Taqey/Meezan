using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.SendTwoFactorLoginOtp;

public sealed record SendTwoFactorLoginOtpCommand(
    string? ChallengeToken,
    string? Channel) : IRequest<AuthActionResult<SendLoginOtpResponseDto>>;
