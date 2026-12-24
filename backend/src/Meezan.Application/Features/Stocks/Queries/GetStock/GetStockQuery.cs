using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Stocks.Queries.GetStock;

public sealed record GetStockQuery(string Ticker) : IRequest<ApiResponse<StockDetailDto>>;
