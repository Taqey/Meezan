using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStockMarketData;

public sealed class UpdateStockMarketDataCommandHandler
    : IRequestHandler<UpdateStockMarketDataCommand, ApiResponse<ManualMarketDataUpdateResponse>>
{
    private readonly IMarketDataAdminService _service;

    public UpdateStockMarketDataCommandHandler(IMarketDataAdminService service)
    {
        _service = service;
    }

    public async Task<ApiResponse<ManualMarketDataUpdateResponse>> Handle(
        UpdateStockMarketDataCommand request,
        CancellationToken cancellationToken)
    {
        var res = await _service.UpdateMarketDataAsync(request.Ticker, request.Request, cancellationToken);
        return res.IsSuccess
            ? ApiResponse<ManualMarketDataUpdateResponse>.Success(res.Value)
            : ApiResponse<ManualMarketDataUpdateResponse>.Failure(res.Error.Message, res.Error.Type);
    }
}
