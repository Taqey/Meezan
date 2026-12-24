using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Dashboard.Common.Helpers;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Queries.GetMonth;

public sealed class GetMonthQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetMonthQuery, ApiResponse<MonthSummaryDto>>
{
    public async Task<ApiResponse<MonthSummaryDto>> Handle(GetMonthQuery request, CancellationToken cancellationToken)
    {
        var picture = MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken));
        return ApiResponse<MonthSummaryDto>.Success(MonthSummary.Of(picture), Messages.Done);
    }
}
