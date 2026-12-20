using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Queries.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler
    : IRequestHandler<GetCurrentUserQuery, AuthActionResult<AuthUserProfileDto>>
{
    private readonly IIdentityAuthService _auth;
    private readonly ICurrentUser _currentUser;

    public GetCurrentUserQueryHandler(IIdentityAuthService auth, ICurrentUser currentUser)
    {
        _auth = auth;
        _currentUser = currentUser;
    }

    public Task<AuthActionResult<AuthUserProfileDto>> Handle(
        GetCurrentUserQuery request,
        CancellationToken cancellationToken)
        => _auth.GetCurrentUserAsync(_currentUser.UserId);
}
