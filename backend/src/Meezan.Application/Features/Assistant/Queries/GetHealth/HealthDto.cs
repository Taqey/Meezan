using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.Features.Assistant.Queries.GetHealth;

public sealed record HealthDto(
    int Score,
    IReadOnlyList<HealthPartDto> Parts,
    HealthPartCode Lowest);
