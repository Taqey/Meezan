using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Assistant.Common.Models;
using Meezan.Application.Features.Assistant.Queries.GetDecisions;
using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class AssistantReadService(ISqlConnectionFactory connections, IAppCache cache) : IAssistantReadService
{
    private const string PlanSql = """
        SELECT d.BirthYear, a.Answers, a.MonthlyAmount, a.LumpSum, a.Way
        FROM [identity].PersonalDetails d
        OUTER APPLY (SELECT TOP (1) x.Answers, x.MonthlyAmount, x.LumpSum, x.Way FROM assistant.Assessments x WHERE x.UserId = d.UserId ORDER BY x.Version DESC) a
        WHERE d.UserId = @UserId;

        SELECT h.AssetClass, SUM(h.Amount) AS Amount FROM money.Holdings h WHERE h.UserId = @UserId GROUP BY h.AssetClass;
        """;

    private const string DecisionsSql = """
        SELECT TOP (50) d.Id, d.Tool, d.Inputs, d.SavedAt FROM assistant.SavedDecisions d WHERE d.UserId = @UserId ORDER BY d.SavedAt DESC, d.Id DESC;
        """;

    public async Task<PlanFacts> GetPlanFactsAsync(string userId, CancellationToken cancellationToken = default) =>
        await cache.ReadAsync(connections, $"assistant:plan:{CacheTags.User(userId)}", CachePolicy.User, [CacheTags.User(userId)], async (connection, token) =>
        {
            await using var grid = await ReadSql.QueryManyAsync(connection, PlanSql, new { UserId = userId }, null, token);
            var plan = await grid.ReadFirstOrDefaultAsync<PlanRow>() ?? new PlanRow();
            var owned = (await grid.ReadAsync<OwnedRow>()).ToDictionary(h => WireEnums.Parse<AssetClass>(h.AssetClass), h => h.Amount);
            return new PlanFacts(plan.Answers ?? "{}", plan.BirthYear, plan.MonthlyAmount, plan.LumpSum ?? 0, plan.Way ?? InvestmentWay.Funds, owned);
        }, cancellationToken);

    public async Task<IReadOnlyList<SavedDecisionDto>> GetDecisionsAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        return (await ReadSql.ListAsync<DecisionRow>(connection, DecisionsSql, new { UserId = userId }, cancellationToken)).ConvertAll(d => d.ToDto());
    }
}
