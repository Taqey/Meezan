using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Queries.GetAdminStocks;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Stocks;

internal sealed class StockRow
{
    public string Ticker { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int? SectorId { get; init; }
    public string State { get; init; } = string.Empty;
    public decimal? Price { get; init; }
    public DateTime? PricedAt { get; init; }

    public AdminStockRowDto ToDto() => new(Ticker, Name, SectorId, WireText.Parse<StockAdminState>(State), Price, WireText.Utc(PricedAt));
}
