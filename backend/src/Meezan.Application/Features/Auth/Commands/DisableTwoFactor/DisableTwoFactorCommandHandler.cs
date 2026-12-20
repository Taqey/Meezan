using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.DisableTwoFactor;

public sealed class DisableTwoFactorCommandHandler
    : IRequestHandler<DisableTwoFactorCommand, AuthActionResult<TwoFactorToggleResponseDto>>
{
    private readonly ITwoFactorAppService _twoFactor;
    private readonly ICurrentUser _currentUser;

    public DisableTwoFactorCommandHandler(ITwoFactorAppService twoFactor, ICurrentUser currentUser)
    {
        _twoFactor = twoFactor;
        _currentUser = currentUser;
    }

    public Task<AuthActionResult<TwoFactorToggleResponseDto>> Handle(
        DisableTwoFactorCommand request,
        CancellationToken cancellationToken)
        => _twoFactor.DisableAsync(_currentUser.UserId, request.Password, request.Code);
}
