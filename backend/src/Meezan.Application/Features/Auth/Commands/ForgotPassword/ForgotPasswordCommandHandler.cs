using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ForgotPassword;

public sealed class ForgotPasswordCommandHandler
    : IRequestHandler<ForgotPasswordCommand, AuthActionResult<ForgotPasswordResponseDto>>
{
    private readonly IPasswordResetAppService _reset;

    public ForgotPasswordCommandHandler(IPasswordResetAppService reset) => _reset = reset;

    public Task<AuthActionResult<ForgotPasswordResponseDto>> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
        => _reset.ForgotAsync(request.Identifier, request.Channel, cancellationToken);
}
