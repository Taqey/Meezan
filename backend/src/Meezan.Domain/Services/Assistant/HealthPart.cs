using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

public sealed record HealthPart(HealthPartCode Code, int Score, int OutOf);
