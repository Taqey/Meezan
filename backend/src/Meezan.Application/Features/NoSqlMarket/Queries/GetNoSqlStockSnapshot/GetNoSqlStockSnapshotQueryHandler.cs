using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlStockSnapshot;

public sealed class GetNoSqlStockSnapshotQueryHandler
    : IRequestHandler<GetNoSqlStockSnapshotQuery, ApiResponse<NoSqlStockSnapshotResultDto>>
{
    private readonly INoSqlMarketReadService _readService;

    public GetNoSqlStockSnapshotQueryHandler(INoSqlMarketReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<NoSqlStockSnapshotResultDto>> Handle(
        GetNoSqlStockSnapshotQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _readService.GetStockSnapshotAsync(request.Ticker, cancellationToken);
        return result is null
            ? ApiResponse<NoSqlStockSnapshotResultDto>.Failure("Stock snapshot not found.")
            : ApiResponse<NoSqlStockSnapshotResultDto>.Success(result);
    }
}
