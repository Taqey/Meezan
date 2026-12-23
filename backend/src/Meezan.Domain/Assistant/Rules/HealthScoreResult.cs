namespace Meezan.Domain.Assistant.Rules;

/// <param name="Lowest">The part furthest from its full mark.</param>
public sealed record HealthScoreResult(int Score, IReadOnlyList<HealthPart> Parts, HealthPartCode Lowest);
