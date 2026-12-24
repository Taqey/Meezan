using MediatR;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(IUserAccounts accounts, IAccountEmails emails) : IRequestHandler<ForgotPasswordCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.FindByEmailAsync(request.Email) is { EmailConfirmed: true } user)
        {
            await emails.SendAsync(AccountEmail.Reset, user.Email, await accounts.CreateEmailCodeAsync(user.Id, EmailCodePurpose.ResetPassword), cancellationToken);
        }

        return ApiResponse.Success(Messages.CodeSent);
    }
}
