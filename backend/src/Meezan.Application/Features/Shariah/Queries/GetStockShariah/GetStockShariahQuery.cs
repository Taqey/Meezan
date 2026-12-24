using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Queries.GetStockShariah;

public sealed record GetStockShariahQuery(string Ticker) : IRequest<ApiResponse<ShariahReportDto>>;
