using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyPasswordResetOtp;

public sealed class VerifyPasswordResetOtpCommandHandler
    : IRequestHandler<VerifyPasswordResetOtpCommand, AuthActionResult<VerifyOtpResponseDto>>
{
    private readonly IPasswordResetAppService _reset;

    public VerifyPasswordResetOtpCommandHandler(IPasswordResetAppService reset) => _reset = reset;

    public Task<AuthActionResult<VerifyOtpResponseDto>> Handle(
        VerifyPasswordResetOtpCommand request,
        CancellationToken cancellationToken)
        => Task.FromResult(_reset.VerifyOtp(request.Identifier, request.Channel, request.Code));
}
