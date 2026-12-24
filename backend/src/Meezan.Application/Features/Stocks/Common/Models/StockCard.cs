using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Enums.Stocks;
using System.Globalization;

namespace Meezan.Application.Features.Stocks.Common.Models;

/// <summary>What lists, filters, maps and medians need from a stock. The whole market fits in memory, so it is loaded once and filtered there.</summary>
/// <param name="GapPct">Distance of the price from fair value; negative is below it.</param>
public sealed record StockCard(
    string Ticker,
    string NameAr,
    string NameEn,
    string? Logo,
    decimal? Price,
    decimal? ChangePct,
    decimal? MarketCap,
    decimal? Pe,
    decimal? Peg,
    decimal? Pb,
    decimal? Eps,
    decimal? GapPct,
    FairMethod? FairMethod,
    int? SectorId,
    ShariahState Shariah,
    IReadOnlyList<string> Indices)
{
    public string Name => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? NameEn : NameAr;
}
