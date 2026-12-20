using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.SetupTwoFactor;

public sealed class SetupTwoFactorCommandHandler
    : IRequestHandler<SetupTwoFactorCommand, AuthActionResult<TwoFactorSetupResultDto>>
{
    private readonly ITwoFactorAppService _twoFactor;
    private readonly ICurrentUser _currentUser;

    public SetupTwoFactorCommandHandler(ITwoFactorAppService twoFactor, ICurrentUser currentUser)
    {
        _twoFactor = twoFactor;
        _currentUser = currentUser;
    }

    public Task<AuthActionResult<TwoFactorSetupResultDto>> Handle(
        SetupTwoFactorCommand request,
        CancellationToken cancellationToken)
        => _twoFactor.SetupAsync(_currentUser.UserId);
}
