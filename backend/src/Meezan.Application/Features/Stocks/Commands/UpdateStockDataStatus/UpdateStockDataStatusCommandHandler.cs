using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStockDataStatus;

public sealed class UpdateStockDataStatusCommandHandler
    : IRequestHandler<UpdateStockDataStatusCommand, ApiResponse<StockDataStatusItem>>
{
    private readonly IMarketDataAdminService _service;

    public UpdateStockDataStatusCommandHandler(IMarketDataAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<StockDataStatusItem>> Handle(
        UpdateStockDataStatusCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _service.UpdateDataStatusAsync(request.Ticker, request.DataStatus, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<StockDataStatusItem>.Success(res.Value)
            : ApiResponse<StockDataStatusItem>.Failure(res.Error.Message, res.Error.Type);
    }
}
