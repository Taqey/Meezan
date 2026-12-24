using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStocks;

public sealed record GetAdminStocksQuery(string? Q, StockAdminState? State, int? SectorId, int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<AdminStockRowDto>>>;
