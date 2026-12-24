using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;
using Meezan.Application.Features.Stocks.Queries.GetStock;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class StockRow
{
    public string Ticker { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string? Logo { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int? SectorId { get; init; }
    public string? Sector { get; init; }
    public bool? IsFinancial { get; init; }
    public decimal? Price { get; init; }
    public decimal? ChangePct { get; init; }
    public decimal? Open { get; init; }
    public decimal? High { get; init; }
    public decimal? Low { get; init; }
    public decimal? MarketCap { get; init; }
    public decimal? Eps { get; init; }
    public decimal? Bvps { get; init; }
    public decimal? Pe { get; init; }
    public decimal? Pb { get; init; }
    public decimal? Peg { get; init; }
    public decimal? EarningsGrowthPct { get; init; }
    public decimal? RevenueGrowthPct { get; init; }
    public DateOnly? GrowthAsOf { get; init; }
    public decimal? S2 { get; init; }
    public decimal? S1 { get; init; }
    public decimal? Pivot { get; init; }
    public decimal? R1 { get; init; }
    public decimal? R2 { get; init; }
    public ShariahState? State { get; init; }
    public bool? HasBoard { get; init; }

    public StockDetailDto ToDto(IReadOnlyList<string> indices, IReadOnlyList<ChartRange> ranges, IReadOnlyList<StockEvent> dividends)
    {
        var input = new FairValueInput(Price, Pe, Peg, EarningsGrowthPct, Eps, Bvps, Currency != "EGP");
        var hasRatios = !FairValue.HasMixedUnits(input);
        var fair = FairValue.Calculate(input).Select(v => new FairValueDto(v.Method, v.Value, v.GapPct, v.Method == FairMethod.Peg ? EarningsGrowthPct : null)).ToList();
        return new(Ticker, Name, IsFinancial == true, indices, fair, State ?? ShariahState.Unknown, ranges)
        {
            Logo = Logo,
            Sector = Sector,
            SectorId = SectorId,
            Price = Price,
            ChangePct = ChangePct,
            Open = Open,
            High = High,
            Low = Low,
            Pe = hasRatios ? Pe : null,
            Peg = hasRatios ? Peg : null,
            Pb = hasRatios ? Pb : null,
            Eps = Eps,
            Bvps = Bvps,
            EarningsGrowth = EarningsGrowthPct,
            RevenueGrowth = RevenueGrowthPct,
            MarketCap = MarketCap,
            GrowthAsOf = GrowthAsOf,
            Dividends = dividends.Count == 0 ? null : [.. dividends.Select(x => new StockDividendDto(x.Day, x.Amount ?? 0, x.PaidOn, Price > 0 ? decimal.Round((x.Amount ?? 0) / Price.Value * 100, 1) : null))],
            HasBoard = HasBoard == true ? true : null,
            Levels = Pivot is null ? null : new(S2!.Value, S1!.Value, Pivot.Value, R1!.Value, R2!.Value),
        };
    }
}
