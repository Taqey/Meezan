using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler
    : IRequestHandler<ChangePasswordCommand, ApiResponse>
{
    private readonly IIdentityAuthService _auth;
    private readonly ICurrentUser _currentUser;

    public ChangePasswordCommandHandler(IIdentityAuthService auth, ICurrentUser currentUser)
    {
        _auth = auth;
        _currentUser = currentUser;
    }

    public Task<ApiResponse> Handle(
        ChangePasswordCommand request,
        CancellationToken cancellationToken)
        => _auth.ChangePasswordAsync(
            _currentUser.UserId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);
}
