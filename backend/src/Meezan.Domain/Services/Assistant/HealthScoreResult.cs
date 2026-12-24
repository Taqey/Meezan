using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

/// <param name="Lowest">The part furthest from its full mark.</param>
public sealed record HealthScoreResult(int Score, IReadOnlyList<HealthPart> Parts, HealthPartCode Lowest);
