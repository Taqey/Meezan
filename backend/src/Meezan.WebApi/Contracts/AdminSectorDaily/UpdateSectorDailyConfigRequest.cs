namespace Meezan.WebApi.Contracts.AdminSectorDaily;

public sealed record UpdateSectorDailyConfigRequest(
    decimal? UsdEgpRate,
    string? WeightingMethod,
    bool? ExternalSectorPullEnabled);
