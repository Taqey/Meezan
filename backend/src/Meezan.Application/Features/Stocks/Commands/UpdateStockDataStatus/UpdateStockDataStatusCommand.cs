using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStockDataStatus;

public sealed record UpdateStockDataStatusCommand(string Ticker, string DataStatus)
    : IRequest<ApiResponse<StockDataStatusItem>>;
