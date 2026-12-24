using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStock;

public sealed record GetAdminStockQuery(string Ticker) : IRequest<ApiResponse<AdminStockDto>>;
