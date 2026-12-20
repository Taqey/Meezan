using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler
    : IRequestHandler<LoginCommand, AuthActionResult<LoginOutcomeDto>>
{
    private readonly IIdentityAuthService _auth;

    public LoginCommandHandler(IIdentityAuthService auth) => _auth = auth;

    public Task<AuthActionResult<LoginOutcomeDto>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
        => _auth.LoginAsync(request.Email, request.Password, cancellationToken);
}
