namespace Meezan.Application.Features.Sectors.Daily.Dtos;

public sealed record UpdateSectorDailyConfigResultDto(
    bool Success,
    bool Recalculated,
    decimal UsdEgpRate,
    string WeightingMethod,
    bool ExternalSectorPullEnabled);
