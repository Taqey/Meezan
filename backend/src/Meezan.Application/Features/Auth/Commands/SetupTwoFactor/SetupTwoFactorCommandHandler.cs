using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Auth.Commands.SetupTwoFactor;

public sealed class SetupTwoFactorCommandHandler(IUserAccounts accounts, ICurrentUser currentUser) : IRequestHandler<SetupTwoFactorCommand, ApiResponse<TwoFactorSetupDto>>
{
    public async Task<ApiResponse<TwoFactorSetupDto>> Handle(SetupTwoFactorCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.FindByIdAsync(currentUser.RequiredId()) is not { } user) return ApiResponse<TwoFactorSetupDto>.Unauthorized(Messages.SessionExpired);
        if (user.TwoFactorEnabled) return ApiResponse<TwoFactorSetupDto>.Conflict(Messages.TwoFactorAlreadyOn);

        var key = await accounts.CreateAuthenticatorKeyAsync(user.Id);
        return ApiResponse<TwoFactorSetupDto>.Success(new(key, $"otpauth://totp/Meezan:{Uri.EscapeDataString(user.Email)}?secret={key}&issuer=Meezan&digits=6"), Messages.Done);
    }
}
