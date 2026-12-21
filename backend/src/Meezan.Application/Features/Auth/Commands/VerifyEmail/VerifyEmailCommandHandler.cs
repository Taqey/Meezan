using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.VerifyEmail;

public sealed class VerifyEmailCommandHandler
    : IRequestHandler<VerifyEmailCommand, ApiResponse<AuthUserProfileDto>>
{
    private readonly IIdentityAuthService _auth;
    private readonly ICurrentUser _currentUser;

    public VerifyEmailCommandHandler(IIdentityAuthService auth, ICurrentUser currentUser)
    {
        _auth = auth;
        _currentUser = currentUser;
    }

    public Task<ApiResponse<AuthUserProfileDto>> Handle(
        VerifyEmailCommand request,
        CancellationToken cancellationToken)
        => _auth.VerifyEmailAsync(_currentUser.UserId, request.Code, cancellationToken);
}
