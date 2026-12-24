using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Common.Models;

public sealed record AdminStockFilter(string? Q, StockAdminState? State, int? SectorId, int Page, int PageSize);
