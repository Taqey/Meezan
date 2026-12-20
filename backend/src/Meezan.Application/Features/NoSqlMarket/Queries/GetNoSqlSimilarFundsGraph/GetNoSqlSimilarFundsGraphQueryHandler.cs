using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlSimilarFundsGraph;

public sealed class GetNoSqlSimilarFundsGraphQueryHandler
    : IRequestHandler<GetNoSqlSimilarFundsGraphQuery, ApiResponse<NoSqlSimilarFundsGraphDto>>
{
    private readonly INoSqlMarketReadService _readService;

    public GetNoSqlSimilarFundsGraphQueryHandler(INoSqlMarketReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<NoSqlSimilarFundsGraphDto>> Handle(
        GetNoSqlSimilarFundsGraphQuery request,
        CancellationToken cancellationToken)
        => ApiResponse<NoSqlSimilarFundsGraphDto>.Success(
            await _readService.GetSimilarFundsGraphAsync(request.Slug, request.Depth, cancellationToken));
}
