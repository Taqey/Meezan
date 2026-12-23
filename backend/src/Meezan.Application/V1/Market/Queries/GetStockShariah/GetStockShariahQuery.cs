using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetStockShariah;

public sealed record GetStockShariahQuery(string Ticker) : IRequest<ApiResponse<ShariahReportDto>>;
