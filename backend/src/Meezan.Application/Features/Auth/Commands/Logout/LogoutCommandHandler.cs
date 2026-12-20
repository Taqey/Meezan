using MediatR;
using Meezan.Application.Common.Interfaces.Security;

namespace Meezan.Application.Features.Auth.Commands.Logout;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly IIdentityAuthService _auth;

    public LogoutCommandHandler(IIdentityAuthService auth) => _auth = auth;

    public Task Handle(LogoutCommand request, CancellationToken cancellationToken)
        => _auth.LogoutAsync(request.RefreshToken, cancellationToken);
}
