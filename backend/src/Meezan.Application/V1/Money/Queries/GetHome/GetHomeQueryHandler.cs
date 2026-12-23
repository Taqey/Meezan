using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Application.V1.Notices.Helpers;
using Meezan.Domain.Money.Rules;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.Queries.GetHome;

public sealed class GetHomeQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetHomeQuery, ApiResponse<HomeDto>>
{
    private const int TrendMonths = 6;

    public async Task<ApiResponse<HomeDto>> Handle(GetHomeQuery request, CancellationToken cancellationToken)
    {
        var home = await money.GetHomeAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken);
        var picture = MoneyPicture.From(home.Money);
        var months = MonthBounds.Starts(picture.Period.Start, home.MonthStarts, TrendMonths);
        return ApiResponse<HomeDto>.Success(new(
            picture.IsReady,
            picture.Pending,
            picture.Period.ToDto(),
            picture.InHand,
            picture.Reserved,
            picture.Limits.ToDto(),
            picture.NextStep(CommitmentNames.Of).ToDto(),
            home.RecentExpenses,
            MonthBounds.Totals(months, home.Spending.Select(d => (d.On, d.Total))),
            MoneyNotices.Of(picture).Count > 0,
            picture.IsReady && picture.Usual.Shortfall > 0 ? picture.Usual.Shortfall : null), Messages.Done);
    }
}
