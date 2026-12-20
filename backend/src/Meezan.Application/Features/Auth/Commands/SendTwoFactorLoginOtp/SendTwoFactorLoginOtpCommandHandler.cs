using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.SendTwoFactorLoginOtp;

public sealed class SendTwoFactorLoginOtpCommandHandler
    : IRequestHandler<SendTwoFactorLoginOtpCommand, AuthActionResult<SendLoginOtpResponseDto>>
{
    private readonly ITwoFactorAppService _twoFactor;

    public SendTwoFactorLoginOtpCommandHandler(ITwoFactorAppService twoFactor) => _twoFactor = twoFactor;

    public Task<AuthActionResult<SendLoginOtpResponseDto>> Handle(
        SendTwoFactorLoginOtpCommand request,
        CancellationToken cancellationToken)
        => _twoFactor.SendLoginOtpAsync(request.ChallengeToken, request.Channel, cancellationToken);
}
