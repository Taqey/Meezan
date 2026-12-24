using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminStocks;

public sealed record AdminStockRowDto(string Ticker, string Name, int? SectorId, StockAdminState State, decimal? Price, DateTime? PricedAt);
