using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStockMarketData;

public sealed record UpdateStockMarketDataCommand(string Ticker, ManualMarketDataUpdateRequest Request)
    : IRequest<ApiResponse<ManualMarketDataUpdateResponse>>;
