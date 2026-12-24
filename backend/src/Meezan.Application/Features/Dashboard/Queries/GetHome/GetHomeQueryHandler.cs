using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Application.Features.Dashboard.Common.Helpers;
using Meezan.Domain.Services.Budget;
using Meezan.Domain.Services.Income;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

public sealed class GetHomeQueryHandler(IMoneyReadService money, IAccountReadService accounts, IWatchReadService watch, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetHomeQuery, ApiResponse<HomeDto>>
{
    private const int TrendMonths = 6;

    public async Task<ApiResponse<HomeDto>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        var home = await money.GetHomeAsync(userId, time.CairoToday(), cancellationToken);
        var picture = MoneyPicture.From(home.Money);
        var months = MonthBounds.Starts(picture.Period.Start, home.MonthStarts, TrendMonths);
        var notices = MoneyNotices.All(picture, await accounts.GetSettingsAsync(userId, cancellationToken), await watch.GetActiveAlertsAsync(userId, cancellationToken));
        return ApiResponse<HomeDto>.Success(new(
            picture.IsReady,
            picture.Pending,
            picture.Period.ToDto(),
            picture.InHand,
            picture.Limits.ToDto(),
            picture.NextStep(CommitmentNames.Of).ToDto(),
            home.RecentExpenses,
            MonthBounds.Totals(months, home.Spending.Select(d => (d.On, d.Total))),
            notices.Count > 0,
            picture.IsReady && picture.Usual.Shortfall > 0 ? picture.Usual.Shortfall : null,
            MoneyDivisions.Of(picture)), Messages.Done);
    }
}
