using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Assistant.Queries.GetEmergency;

public sealed class GetEmergencyQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetEmergencyQuery, ApiResponse<EmergencyDto>>
{
    public async Task<ApiResponse<EmergencyDto>> Handle(GetEmergencyQuery request, CancellationToken cancellationToken)
    {
        var picture = MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken));
        var fund = picture.Emergency;
        return ApiResponse<EmergencyDto>.Success(new(picture.SavedForEmergency, fund.Target, fund.Months, fund.MonthlyNeed, fund.SuggestedTransfer, picture.MovedThisPeriod, fund.MonthsToFinish, picture.Essentials.IsEstimate ? true : null), Messages.Done);
    }
}
