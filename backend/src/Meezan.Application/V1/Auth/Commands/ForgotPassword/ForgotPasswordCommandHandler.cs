using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Auth.Commands.ForgotPassword;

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
