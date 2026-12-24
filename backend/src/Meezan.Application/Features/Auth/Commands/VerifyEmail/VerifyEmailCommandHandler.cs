using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Identity;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Dtos;
using Meezan.Application.Features.Auth.Common.Helpers;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Application.Features.Auth.Commands.VerifyEmail;

public sealed class VerifyEmailCommandHandler(IUnitOfWork work, IUserAccounts accounts, ISessionTokens tokens, TimeProvider time) : IRequestHandler<VerifyEmailCommand, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
    {
        // A confirmed email signs in with its password, never with a code.
        if (await accounts.FindByEmailAsync(request.Body.Email) is not { EmailConfirmed: false } user) return ApiResponse<SessionDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);

        var check = await accounts.CheckEmailCodeAsync(user.Id, EmailCodePurpose.VerifyEmail, request.Body.Code);
        if (check == SecretCheck.LockedOut) return ApiResponse<SessionDto>.Failure(Messages.LockedOut, ErrorType.TooManyRequests);
        if (check == SecretCheck.Wrong) return ApiResponse<SessionDto>.Refused(Messages.CodeWrong, AccountCodes.WrongCode);

        await accounts.ConfirmEmailAsync(user.Id);
        var session = await SessionStart.QueueAsync(work, tokens, user, await accounts.GetRolesAsync(user.Id), Guid.CreateVersion7(), time.UtcNow(), cancellationToken);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionDto>.Success(session, Messages.Done);
    }
}
