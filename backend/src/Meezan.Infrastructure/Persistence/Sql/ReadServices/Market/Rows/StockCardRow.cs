using Meezan.Application.Features.Stocks.Common.Models;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class StockCardRow
{
    public int Id { get; init; }
    public string Ticker { get; init; } = string.Empty;
    public string NameAr { get; init; } = string.Empty;
    public string NameEn { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public string Currency { get; init; } = string.Empty;
    public decimal? Price { get; init; }
    public decimal? ChangePct { get; init; }
    public decimal? MarketCap { get; init; }
    public decimal? Pe { get; init; }
    public decimal? Peg { get; init; }
    public decimal? Pb { get; init; }
    public decimal? Eps { get; init; }
    public decimal? GapPct { get; init; }
    public FairMethod? Method { get; init; }
    public int? SectorId { get; init; }
    public ShariahState? State { get; init; }

    public StockCard ToCard(IReadOnlyList<string> indices)
    {
        var hasRatios = !FairValue.HasMixedUnits(new(Price, Pe, Peg, null, Eps, null, Currency != "EGP"));
        return new(
            Ticker, NameAr, NameEn, Logo, Price, ChangePct, MarketCap,
            hasRatios && Pe > 0 ? Pe : null, hasRatios ? Peg : null, hasRatios ? Pb : null,
            Eps, GapPct, Method, SectorId, State ?? ShariahState.Unknown, indices);
    }
}
