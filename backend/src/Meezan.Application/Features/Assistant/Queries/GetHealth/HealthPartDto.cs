using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.Features.Assistant.Queries.GetHealth;

public sealed record HealthPartDto(
    HealthPartCode Code,
    int Score,
    int OutOf);
