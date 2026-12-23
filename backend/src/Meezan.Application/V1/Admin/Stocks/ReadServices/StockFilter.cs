using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.ReadServices;

public sealed record StockFilter(string? Q, StockAdminState? State, int? SectorId, int Page, int PageSize);
