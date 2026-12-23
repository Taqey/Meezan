using System.Text.Json;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Infrastructure.ReadServicesV1.Assistant;

internal sealed class DecisionRow
{
    public long Id { get; init; }
    public string Tool { get; init; } = string.Empty;
    public string Inputs { get; init; } = "{}";
    public DateTime SavedAt { get; init; }

    public SavedDecisionDto ToDto() => new(Id, Tool, JsonSerializer.Deserialize<Dictionary<string, decimal>>(Inputs)!, DateTime.SpecifyKind(SavedAt, DateTimeKind.Utc));
}
