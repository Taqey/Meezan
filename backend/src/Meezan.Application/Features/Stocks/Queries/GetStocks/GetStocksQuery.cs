using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Queries.GetStocks;

public sealed record GetStocksQuery(StockQuery Query) : IRequest<ApiResponse<PageDto<StockRowDto>>>;
