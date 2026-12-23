using Meezan.Domain.Assistant;
using Meezan.Domain.Money;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface IAssistantRepository
{
    Task<Assessment?> GetLatestAssessmentAsync(string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyDictionary<string, decimal>> GetAssumptionsAsync(CancellationToken cancellationToken = default);
    Task<Assumption?> GetAssumptionAsync(string key, CancellationToken cancellationToken = default);
    Task<SavedDecision?> GetDecisionAsync(string userId, long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PortfolioPick>> GetPicksAsync(string userId, CancellationToken cancellationToken = default);
    void Add(Assessment assessment);
    void Add(Assumption assumption);
    void Add(SavedDecision decision);
    void Remove(SavedDecision decision);
    void Add(Holding holding);
    void Add(PortfolioPick pick);
    void Remove(PortfolioPick pick);
}
