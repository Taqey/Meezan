namespace Meezan.WebApi.Contracts.AdminSectorDaily;

public sealed record RecomputeRangeRequest(DateOnly FromDate, DateOnly ToDate);
