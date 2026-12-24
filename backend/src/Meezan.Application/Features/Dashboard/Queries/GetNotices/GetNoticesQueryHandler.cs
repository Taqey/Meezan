using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Dashboard.Common.Helpers;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Queries.GetNotices;

public sealed class GetNoticesQueryHandler(IMoneyReadService money, IWatchReadService watch, IAccountReadService accounts, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetNoticesQuery, ApiResponse<IReadOnlyList<NoticeDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<NoticeDto>>> Handle(GetNoticesQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        var picture = MoneyPicture.From(await money.GetFactsAsync(userId, time.CairoToday(), cancellationToken));
        var settings = await accounts.GetSettingsAsync(userId, cancellationToken);
        return ApiResponse<IReadOnlyList<NoticeDto>>.Success(MoneyNotices.All(picture, settings, await watch.GetActiveAlertsAsync(userId, cancellationToken)), Messages.Done);
    }
}
