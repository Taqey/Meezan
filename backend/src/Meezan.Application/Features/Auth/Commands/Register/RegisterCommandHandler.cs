using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler
    : IRequestHandler<RegisterCommand, AuthActionResult<AuthSessionResultDto>>
{
    private readonly IIdentityAuthService _auth;

    public RegisterCommandHandler(IIdentityAuthService auth) => _auth = auth;

    public Task<AuthActionResult<AuthSessionResultDto>> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
        => _auth.RegisterAsync(request.Email, request.Password, request.FullName, request.PhoneNumber, cancellationToken);
}
