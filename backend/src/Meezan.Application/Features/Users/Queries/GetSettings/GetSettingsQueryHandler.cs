using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Users.Common.Dtos;

namespace Meezan.Application.Features.Users.Queries.GetSettings;

public sealed class GetSettingsQueryHandler(IAccountReadService accounts, ICurrentUser currentUser) : IRequestHandler<GetSettingsQuery, ApiResponse<UserSettingsDto>>
{
    public async Task<ApiResponse<UserSettingsDto>> Handle(GetSettingsQuery request, CancellationToken cancellationToken) =>
        await accounts.GetSettingsAsync(currentUser.RequiredId(), cancellationToken) is { } settings
            ? ApiResponse<UserSettingsDto>.Success(settings, Messages.Done)
            : ApiResponse<UserSettingsDto>.Unauthorized(Messages.SessionExpired);
}
