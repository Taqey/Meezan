using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Portfolio.ReadServices;

namespace Meezan.Application.V1.Portfolio.Queries.GetPicks;

public sealed class GetPicksQueryHandler(IPortfolioReadService portfolio, ICurrentUser currentUser) : IRequestHandler<GetPicksQuery, ApiResponse<PicksDto>>
{
    public async Task<ApiResponse<PicksDto>> Handle(GetPicksQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PicksDto>.Success(new(await portfolio.GetPicksAsync(currentUser.RequiredId(), cancellationToken)), Messages.Done);
}
