using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Users.Common.Dtos;

namespace Meezan.Application.Features.Users.Queries.GetAccount;

public sealed class GetAccountQueryHandler(IAccountReadService accounts, ICurrentUser currentUser) : IRequestHandler<GetAccountQuery, ApiResponse<AccountDto>>
{
    public async Task<ApiResponse<AccountDto>> Handle(GetAccountQuery request, CancellationToken cancellationToken) =>
        await accounts.GetAccountAsync(currentUser.RequiredId(), cancellationToken) is { } account
            ? ApiResponse<AccountDto>.Success(account, Messages.Done)
            : ApiResponse<AccountDto>.Unauthorized(Messages.SessionExpired);
}
