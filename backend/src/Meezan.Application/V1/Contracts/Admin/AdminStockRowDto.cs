namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminStockRowDto(string Ticker, string Name, int? SectorId, StockAdminState State, decimal? Price, DateTime? PricedAt);
