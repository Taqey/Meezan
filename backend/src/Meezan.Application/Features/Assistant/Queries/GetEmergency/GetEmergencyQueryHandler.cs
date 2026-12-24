using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Assistant.Queries.GetEmergency;

public sealed class GetEmergencyQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetEmergencyQuery, ApiResponse<EmergencyDto>>
{
    public async Task<ApiResponse<EmergencyDto>> Handle(GetEmergencyQuery request, CancellationToken cancellationToken)
    {
        var picture = MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken));
        var fund = picture.Emergency;
        return ApiResponse<EmergencyDto>.Success(new(
            picture.Facts.EmergencyFund,
            fund.Target,
            fund.Months,
            fund.MonthlyNeed,
            picture.Division.Emergency,
            picture.Transfer.Percent,
            picture.EmergencyFacts,
            picture.MovedToEmergency > 0,
            picture.MonthsToFinish,
            picture.Essentials.IsEstimate ? true : null,
            picture.TakenFromEmergency > 0 ? picture.TakenFromEmergency : null,
            picture.TakenFromEmergency > 0 && picture.Transfer.Planned > 0 ? (int)Math.Ceiling(picture.TakenFromEmergency / picture.Transfer.Planned) : null), Messages.Done);
    }
}
