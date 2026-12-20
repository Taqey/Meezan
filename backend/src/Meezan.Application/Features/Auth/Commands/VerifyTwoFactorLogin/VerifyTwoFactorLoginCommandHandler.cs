using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyTwoFactorLogin;

public sealed class VerifyTwoFactorLoginCommandHandler
    : IRequestHandler<VerifyTwoFactorLoginCommand, AuthActionResult<AuthSessionResultDto>>
{
    private readonly ITwoFactorAppService _twoFactor;

    public VerifyTwoFactorLoginCommandHandler(ITwoFactorAppService twoFactor) => _twoFactor = twoFactor;

    public Task<AuthActionResult<AuthSessionResultDto>> Handle(
        VerifyTwoFactorLoginCommand request,
        CancellationToken cancellationToken)
        => _twoFactor.VerifyLoginAsync(request.ChallengeToken, request.Code, request.Method, cancellationToken);
}
