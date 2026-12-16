namespace Meezan.Application.Features.Scraping.Services;

/// <summary>
/// Per-sector aggregated ratio lists (raw values, not yet a median).
/// Computed once per scrape run; passed into BuildMethodEstimates per-stock.
/// </summary>
public record SectorMedians(
    List<double> PeValues,
    List<double> PbValues,
    List<SectorPeerData> Peers
);
