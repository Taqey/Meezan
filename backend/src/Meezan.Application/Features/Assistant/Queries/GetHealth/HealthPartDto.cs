using Meezan.Domain.Enums.Assistant;

namespace Meezan.Application.Features.Assistant.Queries.GetHealth;

public sealed record HealthPartDto(
    HealthPartCode Code,
    int Score,
    int OutOf);
