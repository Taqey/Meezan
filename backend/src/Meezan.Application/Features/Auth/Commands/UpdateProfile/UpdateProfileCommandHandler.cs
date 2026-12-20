using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.UpdateProfile;

public sealed class UpdateProfileCommandHandler
    : IRequestHandler<UpdateProfileCommand, ApiResponse<AuthUserProfileDto>>
{
    private readonly IIdentityAuthService _auth;
    private readonly ICurrentUser _currentUser;

    public UpdateProfileCommandHandler(IIdentityAuthService auth, ICurrentUser currentUser)
    {
        _auth = auth;
        _currentUser = currentUser;
    }

    public Task<ApiResponse<AuthUserProfileDto>> Handle(
        UpdateProfileCommand request,
        CancellationToken cancellationToken)
        => _auth.UpdateProfileAsync(
            _currentUser.UserId,
            request.FullName,
            request.Email,
            request.PhoneNumber,
            cancellationToken);
}
