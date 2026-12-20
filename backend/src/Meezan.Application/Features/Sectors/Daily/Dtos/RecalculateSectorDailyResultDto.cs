namespace Meezan.Application.Features.Sectors.Daily.Dtos;

public sealed record RecalculateSectorDailyResultDto(
    bool Success,
    int Count,
    DateOnly? TradingDate,
    DateTime? ComputedAt);
