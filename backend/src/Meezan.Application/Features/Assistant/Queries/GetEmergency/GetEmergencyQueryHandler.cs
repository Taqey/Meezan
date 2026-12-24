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
            picture.SavedForEmergency,
            fund.Target,
            fund.Months,
            fund.MonthlyNeed,
            picture.Division.Emergency,
            picture.Transfer.Percent,
            picture.EmergencyFacts,
            picture.MovedToSavings > 0,
            picture.MonthsToFinish,
            picture.Essentials.IsEstimate ? true : null), Messages.Done);
    }
}
