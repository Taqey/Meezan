using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Account.ReadServices;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Application.V1.Notices.Helpers;
using Meezan.Application.V1.Watch.ReadServices;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Notices.Queries.GetNotices;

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
