using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetStockFacets;

/// <summary>How many stocks each filter would leave, with the other filters applied.</summary>
public sealed record GetStockFacetsQuery(StockQuery Query) : IRequest<ApiResponse<StockFacetsDto>>;
