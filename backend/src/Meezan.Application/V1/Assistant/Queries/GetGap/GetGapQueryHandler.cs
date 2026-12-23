using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Assistant.Queries.GetGap;

public sealed class GetGapQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetGapQuery, ApiResponse<GapDto>>
{
    public async Task<ApiResponse<GapDto>> Handle(GetGapQuery request, CancellationToken cancellationToken)
    {
        var picture = MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken));
        return ApiResponse<GapDto>.Success(new(picture.Usual.Shortfall, picture.Facts.PlannedEssentials ?? 0, picture.MonthlyReserve, picture.UsualIncome), Messages.Done);
    }
}
