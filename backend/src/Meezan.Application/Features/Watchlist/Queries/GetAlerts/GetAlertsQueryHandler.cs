using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Watchlist.Queries.GetAlerts;

public sealed class GetAlertsQueryHandler(IWatchReadService watch, ICurrentUser currentUser) : IRequestHandler<GetAlertsQuery, ApiResponse<IReadOnlyList<AlertDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AlertDto>>> Handle(GetAlertsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AlertDto>>.Success(await watch.GetAlertsAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
