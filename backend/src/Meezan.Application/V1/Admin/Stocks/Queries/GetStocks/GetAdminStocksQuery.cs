using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetStocks;

public sealed record GetAdminStocksQuery(string? Q, StockAdminState? State, int? SectorId, int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<AdminStockRowDto>>>;
