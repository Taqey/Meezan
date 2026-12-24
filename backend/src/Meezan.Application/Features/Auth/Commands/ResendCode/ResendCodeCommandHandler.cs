using MediatR;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.ResendCode;

public sealed class ResendCodeCommandHandler(IUserAccounts accounts, IAccountEmails emails) : IRequestHandler<ResendCodeCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(ResendCodeCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.FindByEmailAsync(request.Email) is { EmailConfirmed: false } user)
        {
            await emails.SendAsync(AccountEmail.Verify, user.Email, await accounts.CreateEmailCodeAsync(user.Id, EmailCodePurpose.VerifyEmail), cancellationToken);
        }

        return ApiResponse.Success(Messages.CodeSent);
    }
}
