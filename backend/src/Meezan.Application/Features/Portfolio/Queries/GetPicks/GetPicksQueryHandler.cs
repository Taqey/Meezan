using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Portfolio.Common.Dtos;

namespace Meezan.Application.Features.Portfolio.Queries.GetPicks;

public sealed class GetPicksQueryHandler(IPortfolioReadService portfolio, ICurrentUser currentUser) : IRequestHandler<GetPicksQuery, ApiResponse<PicksDto>>
{
    public async Task<ApiResponse<PicksDto>> Handle(GetPicksQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PicksDto>.Success(new(await portfolio.GetPicksAsync(currentUser.RequiredId(), cancellationToken)), Messages.Done);
}
