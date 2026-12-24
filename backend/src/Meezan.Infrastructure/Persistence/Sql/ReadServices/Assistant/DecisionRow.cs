using Meezan.Application.Features.Assistant.Queries.GetDecisions;
using System.Text.Json;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class DecisionRow
{
    public long Id { get; init; }
    public string Tool { get; init; } = string.Empty;
    public string Inputs { get; init; } = "{}";
    public DateTime SavedAt { get; init; }

    public SavedDecisionDto ToDto() => new(Id, Tool, JsonSerializer.Deserialize<Dictionary<string, decimal>>(Inputs)!, DateTime.SpecifyKind(SavedAt, DateTimeKind.Utc));
}
