using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlFundHistory;

public sealed class GetNoSqlFundHistoryQueryHandler
    : IRequestHandler<GetNoSqlFundHistoryQuery, ApiResponse<NoSqlFundHistoryDto>>
{
    private readonly INoSqlMarketReadService _readService;

    public GetNoSqlFundHistoryQueryHandler(INoSqlMarketReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<NoSqlFundHistoryDto>> Handle(
        GetNoSqlFundHistoryQuery request,
        CancellationToken cancellationToken)
        => ApiResponse<NoSqlFundHistoryDto>.Success(
            await _readService.GetFundHistoryAsync(request.Slug, request.Range, cancellationToken));
}
