using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Account.Queries.GetSettings;

public sealed class GetSettingsQueryHandler(IAccountReadService accounts, ICurrentUser currentUser) : IRequestHandler<GetSettingsQuery, ApiResponse<UserSettingsDto>>
{
    public async Task<ApiResponse<UserSettingsDto>> Handle(GetSettingsQuery request, CancellationToken cancellationToken) =>
        await accounts.GetSettingsAsync(currentUser.RequiredId(), cancellationToken) is { } settings
            ? ApiResponse<UserSettingsDto>.Success(settings, Messages.Done)
            : ApiResponse<UserSettingsDto>.Unauthorized(Messages.SessionExpired);
}
