using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Queries.GetTwoFactorStatus;

public sealed class GetTwoFactorStatusQueryHandler
    : IRequestHandler<GetTwoFactorStatusQuery, AuthActionResult<TwoFactorStatusDto>>
{
    private readonly ITwoFactorAppService _twoFactor;
    private readonly ICurrentUser _currentUser;

    public GetTwoFactorStatusQueryHandler(ITwoFactorAppService twoFactor, ICurrentUser currentUser)
    {
        _twoFactor = twoFactor;
        _currentUser = currentUser;
    }

    public Task<AuthActionResult<TwoFactorStatusDto>> Handle(
        GetTwoFactorStatusQuery request,
        CancellationToken cancellationToken)
        => _twoFactor.GetStatusAsync(_currentUser.UserId);
}
