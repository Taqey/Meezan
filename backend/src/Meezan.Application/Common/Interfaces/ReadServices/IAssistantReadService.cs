using Meezan.Application.Features.Assistant.Common.Models;
using Meezan.Application.Features.Assistant.Queries.GetDecisions;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IAssistantReadService
{
    Task<PlanFacts> GetPlanFactsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SavedDecisionDto>> GetDecisionsAsync(string userId, CancellationToken cancellationToken = default);
}
