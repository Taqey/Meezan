using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Assistant;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Stocks;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class AssistantRepository(MeezanDbContext context) : IAssistantRepository
{
    public Task<Assessment?> GetLatestAssessmentAsync(string userId, CancellationToken cancellationToken = default) =>
        context.Assessments.Where(x => x.UserId == userId).OrderByDescending(x => x.Version).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<string, decimal>> GetAssumptionsAsync(CancellationToken cancellationToken = default) =>
        await context.Assumptions.ToDictionaryAsync(x => x.Key, x => x.Value, cancellationToken);

    public Task<Assumption?> GetAssumptionAsync(string key, CancellationToken cancellationToken = default) =>
        context.Assumptions.SingleOrDefaultAsync(x => x.Key == key, cancellationToken);

    public Task<SavedDecision?> GetDecisionAsync(string userId, long id, CancellationToken cancellationToken = default) =>
        context.SavedDecisions.SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PortfolioPick>> GetPicksAsync(string userId, CancellationToken cancellationToken = default) =>
        await context.PortfolioPicks.Where(x => x.UserId == userId).ToListAsync(cancellationToken);

    public void Add(Assessment assessment) => context.Add(assessment);

    public void Add(Assumption assumption) => context.Add(assumption);

    public void Add(SavedDecision decision) => context.Add(decision);

    public void Remove(SavedDecision decision) => context.Remove(decision);

    public void Add(Holding holding) => context.Add(holding);

    public void Add(PortfolioPick pick) => context.Add(pick);

    public void Remove(PortfolioPick pick) => context.Remove(pick);
}
