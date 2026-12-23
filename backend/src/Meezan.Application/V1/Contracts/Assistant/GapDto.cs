namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record GapDto(
    decimal Shortfall,
    decimal Essentials,
    decimal Reserved,
    decimal UsualIncome);
