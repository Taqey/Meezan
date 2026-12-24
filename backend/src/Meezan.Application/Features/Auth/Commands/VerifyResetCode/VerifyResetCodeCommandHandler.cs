using MediatR;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.VerifyResetCode;

public sealed class VerifyResetCodeCommandHandler(IUserAccounts accounts) : IRequestHandler<VerifyResetCodeCommand, ApiResponse<ResetTokenDto>>
{
    public async Task<ApiResponse<ResetTokenDto>> Handle(VerifyResetCodeCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.FindByEmailAsync(request.Body.Email) is not { EmailConfirmed: true } user) return ApiResponse<ResetTokenDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);

        var check = await accounts.CheckEmailCodeAsync(user.Id, EmailCodePurpose.ResetPassword, request.Body.Code);
        if (check == SecretCheck.LockedOut) return ApiResponse<ResetTokenDto>.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong) return ApiResponse<ResetTokenDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);
        return ApiResponse<ResetTokenDto>.Success(new(await accounts.CreateResetTokenAsync(user.Id)), Messages.Done);
    }
}
