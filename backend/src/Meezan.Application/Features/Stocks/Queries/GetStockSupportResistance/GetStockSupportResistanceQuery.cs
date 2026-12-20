using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Features.Stocks.Queries.GetStockSupportResistance;

public record GetStockSupportResistanceQuery(string Ticker) : IRequest<ApiResponse<SupportResistanceDto>>;
