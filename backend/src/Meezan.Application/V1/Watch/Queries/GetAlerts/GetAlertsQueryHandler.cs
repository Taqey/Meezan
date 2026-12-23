using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Watch.ReadServices;

namespace Meezan.Application.V1.Watch.Queries.GetAlerts;

public sealed class GetAlertsQueryHandler(IWatchReadService watch, ICurrentUser currentUser) : IRequestHandler<GetAlertsQuery, ApiResponse<IReadOnlyList<AlertDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<AlertDto>>> Handle(GetAlertsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<AlertDto>>.Success(await watch.GetAlertsAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
