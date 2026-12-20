using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.EnableTwoFactor;

public sealed class EnableTwoFactorCommandHandler
    : IRequestHandler<EnableTwoFactorCommand, AuthActionResult<TwoFactorToggleResponseDto>>
{
    private readonly ITwoFactorAppService _twoFactor;
    private readonly ICurrentUser _currentUser;

    public EnableTwoFactorCommandHandler(ITwoFactorAppService twoFactor, ICurrentUser currentUser)
    {
        _twoFactor = twoFactor;
        _currentUser = currentUser;
    }

    public Task<AuthActionResult<TwoFactorToggleResponseDto>> Handle(
        EnableTwoFactorCommand request,
        CancellationToken cancellationToken)
        => _twoFactor.EnableAsync(_currentUser.UserId, request.Code);
}
