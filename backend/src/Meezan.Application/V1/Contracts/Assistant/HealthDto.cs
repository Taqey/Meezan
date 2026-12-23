using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record HealthDto(
    int Score,
    IReadOnlyList<HealthPartDto> Parts,
    HealthPartCode Lowest);
