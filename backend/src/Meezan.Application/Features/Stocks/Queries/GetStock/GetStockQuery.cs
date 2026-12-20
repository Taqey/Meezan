using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.GetStock;

public record GetStockQuery(string Ticker) : IRequest<ApiResponse<MarketDataDto>>;
