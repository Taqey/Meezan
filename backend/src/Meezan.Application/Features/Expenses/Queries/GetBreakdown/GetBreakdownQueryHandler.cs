using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Expenses.Common.Helpers;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Expenses.Queries.GetBreakdown;

public sealed class GetBreakdownQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetBreakdownQuery, ApiResponse<IReadOnlyList<BreakdownSliceDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<BreakdownSliceDto>>> Handle(GetBreakdownQuery request, CancellationToken cancellationToken)
    {
        var (userId, today) = (currentUser.RequiredId(), time.CairoToday());
        var month = MoneyPicture.From(await money.GetFactsAsync(userId, today, cancellationToken)).Period.Start;
        var withoutRent = StatsPeriods.LeavesOutRent(request.Unit);
        var history = await money.GetSpendingAsync(userId, StatsPeriods.From(request.Unit, today, month), withoutRent, cancellationToken);
        var starts = StatsPeriods.Starts(request.Unit, today, month, history.MonthStarts);
        var index = starts.Select(StatsPeriods.Key).ToList().IndexOf(request.Key);
        if (index < 0) return ApiResponse<IReadOnlyList<BreakdownSliceDto>>.NotFound(Messages.PeriodUnknown);

        var until = index + 1 < starts.Count ? starts[index + 1] : today.AddDays(1);
        return ApiResponse<IReadOnlyList<BreakdownSliceDto>>.Success(await money.GetBreakdownAsync(userId, starts[index], until, request.ParentId, withoutRent, cancellationToken), Messages.Done);
    }
}
