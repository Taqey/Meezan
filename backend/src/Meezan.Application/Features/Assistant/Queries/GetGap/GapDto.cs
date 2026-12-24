namespace Meezan.Application.Features.Assistant.Queries.GetGap;

public sealed record GapDto(
    decimal Shortfall,
    decimal Essentials,
    decimal Reserved,
    decimal UsualIncome);
