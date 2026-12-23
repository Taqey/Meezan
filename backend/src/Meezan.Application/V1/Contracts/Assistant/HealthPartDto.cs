using Meezan.Domain.Assistant.Rules;

namespace Meezan.Application.V1.Contracts.Assistant;

public sealed record HealthPartDto(
    HealthPartCode Code,
    int Score,
    int OutOf);
