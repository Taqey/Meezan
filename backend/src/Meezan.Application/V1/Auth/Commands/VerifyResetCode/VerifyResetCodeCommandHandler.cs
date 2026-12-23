using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Application.V1.Auth.Interfaces;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Auth.Commands.VerifyResetCode;

public sealed class VerifyResetCodeCommandHandler(IUserAccounts accounts) : IRequestHandler<VerifyResetCodeCommand, ApiResponse<ResetTokenDto>>
{
    public async Task<ApiResponse<ResetTokenDto>> Handle(VerifyResetCodeCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.FindByEmailAsync(request.Body.Email) is not { EmailConfirmed: true } user) return ApiResponse<ResetTokenDto>.Failure(Messages.CodeWrong);

        var check = await accounts.CheckEmailCodeAsync(user.Id, EmailCodePurpose.ResetPassword, request.Body.Code);
        if (check == SecretCheck.LockedOut) return ApiResponse<ResetTokenDto>.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong) return ApiResponse<ResetTokenDto>.Failure(Messages.CodeWrong);
        return ApiResponse<ResetTokenDto>.Success(new(await accounts.CreateResetTokenAsync(user.Id)), Messages.Done);
    }
}
