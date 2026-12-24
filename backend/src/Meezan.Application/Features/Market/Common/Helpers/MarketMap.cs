using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Dtos;
using Meezan.Application.Features.Stocks.Common.Helpers;
using Meezan.Application.Features.Stocks.Common.Models;

namespace Meezan.Application.Features.Market.Common.Helpers;

/// <summary>The tiles of a map: indices, sectors, or the stocks inside one of them.</summary>
public static class MarketMap
{
    public static IReadOnlyList<MapTileDto>? Of(string of, IReadOnlyList<StockCard> stocks, IReadOnlyList<IndexRowDto> indices, IReadOnlyList<SectorRowDto> sectors)
    {
        if (of == "indices") return [.. indices.Select(i => new MapTileDto(i.Code, i.Name, i.Stocks, i.ChangePct))];
        if (of == "sectors") return [.. SectorRows.WithNumbers(sectors, stocks).Select(s => new MapTileDto(s.Id.ToString(), s.Name, stocks.Where(x => x.SectorId == s.Id).Sum(x => x.MarketCap ?? 0), s.ChangePct))];
        if (of.Split(':', 2) is not [var kind, var key]) return null;

        var inside = kind switch
        {
            "index" when indices.Any(i => i.Code == StockFilter.IndexCode(key)) => stocks.Where(s => s.Indices.Contains(StockFilter.IndexCode(key))),
            "sector" when int.TryParse(key, out var id) && sectors.Any(s => s.Id == id) => stocks.Where(s => s.SectorId == id),
            _ => null,
        };
        return inside is null ? null : [.. inside.Where(s => s.MarketCap > 0).OrderByDescending(s => s.MarketCap).Select(s => new MapTileDto(s.Ticker, s.Name, s.MarketCap!.Value, s.ChangePct))];
    }
}
