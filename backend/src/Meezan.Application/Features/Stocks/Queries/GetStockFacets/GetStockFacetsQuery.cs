using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Queries.GetStockFacets;

/// <summary>How many stocks each filter would leave, with the other filters applied.</summary>
public sealed record GetStockFacetsQuery(StockQuery Query) : IRequest<ApiResponse<StockFacetsDto>>;
