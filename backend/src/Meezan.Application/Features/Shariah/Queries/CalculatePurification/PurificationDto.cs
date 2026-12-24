namespace Meezan.Application.Features.Shariah.Queries.CalculatePurification;

public sealed record PurificationDto(
    decimal Amount,
    IReadOnlyList<string> Missing,
    decimal? Rate = null);
