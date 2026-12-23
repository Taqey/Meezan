using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Queries.GetAccount;

public sealed class GetAccountQueryHandler(IAccountReadService accounts, ICurrentUser currentUser) : IRequestHandler<GetAccountQuery, ApiResponse<AccountDto>>
{
    public async Task<ApiResponse<AccountDto>> Handle(GetAccountQuery request, CancellationToken cancellationToken) =>
        await accounts.GetAccountAsync(currentUser.RequiredId(), cancellationToken) is { } account
            ? ApiResponse<AccountDto>.Success(account, Messages.Done)
            : ApiResponse<AccountDto>.Unauthorized(Messages.SessionExpired);
}
