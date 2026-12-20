using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Stocks.Commands.RemoveStockFromIndex;

public sealed record RemoveStockFromIndexCommand(int StockId, int IndexId) : IRequest<ApiResponse>;
