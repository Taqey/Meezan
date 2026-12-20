using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, AuthActionResult<AuthSessionResultDto>>
{
    private readonly IIdentityAuthService _auth;

    public RefreshTokenCommandHandler(IIdentityAuthService auth) => _auth = auth;

    public Task<AuthActionResult<AuthSessionResultDto>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
        => _auth.RefreshAsync(request.RefreshToken, cancellationToken);
}
