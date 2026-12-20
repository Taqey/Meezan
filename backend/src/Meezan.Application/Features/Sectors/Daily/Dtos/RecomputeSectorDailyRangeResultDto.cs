namespace Meezan.Application.Features.Sectors.Daily.Dtos;

public sealed record RecomputeSectorDailyRangeResultDto(
    bool Success,
    int DaysProcessed,
    int RowsRecomputed);
