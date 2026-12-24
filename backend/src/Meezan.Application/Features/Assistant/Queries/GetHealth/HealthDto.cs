using Meezan.Domain.Enums.Assistant;

namespace Meezan.Application.Features.Assistant.Queries.GetHealth;

public sealed record HealthDto(
    int Score,
    IReadOnlyList<HealthPartDto> Parts,
    HealthPartCode Lowest);
