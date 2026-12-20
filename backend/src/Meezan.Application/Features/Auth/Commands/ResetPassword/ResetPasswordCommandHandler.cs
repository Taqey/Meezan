using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler
    : IRequestHandler<ResetPasswordCommand, AuthActionResult<string>>
{
    private readonly IPasswordResetAppService _reset;

    public ResetPasswordCommandHandler(IPasswordResetAppService reset) => _reset = reset;

    public Task<AuthActionResult<string>> Handle(
        ResetPasswordCommand request,
        CancellationToken cancellationToken)
        => _reset.ResetAsync(request.ResetToken, request.NewPassword, cancellationToken);
}
