using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.Queries.GetStats;

public sealed class GetStatsQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetStatsQuery, ApiResponse<StatsDto>>
{
    public async Task<ApiResponse<StatsDto>> Handle(GetStatsQuery request, CancellationToken cancellationToken)
    {
        var (userId, today) = (currentUser.RequiredId(), time.CairoToday());
        var month = MoneyPicture.From(await money.GetFactsAsync(userId, today, cancellationToken)).Period.Start;
        var history = await money.GetSpendingAsync(userId, StatsPeriods.From(request.Unit, today, month), StatsPeriods.LeavesOutRent(request.Unit), cancellationToken);
        var starts = StatsPeriods.Starts(request.Unit, today, month, history.MonthStarts);
        var stats = SpendingStats.Build(starts, [.. history.Days.Select(d => (d.On, d.Total))], today, StatsPeriods.AtLeast(request.Unit));
        return ApiResponse<StatsDto>.Success(new(request.Unit, stats.Average, [.. stats.Periods.Select(p => new StatsPeriodDto(StatsPeriods.Key(p.Start), p.Start, p.Total))], stats.CompareWith), Messages.Done);
    }
}
