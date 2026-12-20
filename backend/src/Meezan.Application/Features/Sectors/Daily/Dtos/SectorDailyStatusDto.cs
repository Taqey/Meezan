namespace Meezan.Application.Features.Sectors.Daily.Dtos;

public sealed record SectorDailyStatusDto(
    decimal UsdEgpRate,
    string WeightingMethod,
    bool ExternalSectorPullEnabled,
    string ExternalSectorPullStatus,
    DateOnly? LatestTradingDate,
    DateTime? LastComputedAt,
    int TotalSectors,
    List<SectorDailyItemStatusDto> Sectors);
