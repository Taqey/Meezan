namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Lightweight projection of a scraped stock used for sector-median computation.
/// </summary>
public record SectorPeerData(
    int StockId,
    int? SectorId,
    decimal? PeRatio,
    decimal? PbRatio
);
