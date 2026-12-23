using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetStock;

public sealed record GetStockQuery(string Ticker) : IRequest<ApiResponse<StockDetailDto>>;
