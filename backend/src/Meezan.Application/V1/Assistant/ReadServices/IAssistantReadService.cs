using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Assistant.ReadServices;

public interface IAssistantReadService
{
    Task<PlanFacts> GetPlanFactsAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SavedDecisionDto>> GetDecisionsAsync(string userId, CancellationToken cancellationToken = default);
}
