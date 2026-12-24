using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Queries.GetGap;

public sealed class GetGapQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetGapQuery, ApiResponse<GapDto>>
{
    public async Task<ApiResponse<GapDto>> Handle(GetGapQuery request, CancellationToken cancellationToken)
    {
        var picture = MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken));
        return ApiResponse<GapDto>.Success(new(picture.Usual.Shortfall, picture.Facts.PlannedEssentials ?? 0, picture.MonthlyReserve, picture.UsualIncome), Messages.Done);
    }
}
