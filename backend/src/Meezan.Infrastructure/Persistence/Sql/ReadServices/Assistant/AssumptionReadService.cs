using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Assistant.Common.Models;
using Meezan.Domain.Constants;
using Meezan.Domain.Enums.Money;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class AssumptionReadService(ISqlConnectionFactory connections, IAppCache cache) : IAssumptionReadService
{
    private const string Sql = """
        SELECT a.[Key], a.Value, a.AsOf FROM assistant.Assumptions a;
        SELECT g.Karat, g.PricePerGram, g.PricedOn, g.Source FROM market.GoldQuotes g WHERE g.Karat IN (21, 24);
        """;

    private static readonly AssetClass[] Buckets = [.. Enum.GetValues<AssetClass>().Where(b => b != AssetClass.Stocks)];

    public async Task<AssumptionSet> GetAsync(CancellationToken cancellationToken = default) =>
        await cache.ReadAsync(connections, "assistant:assumptions:dated", CachePolicy.Reference, [CacheTags.Assumptions], async (connection, token) =>
        {
            await using var grid = await ReadSql.QueryManyAsync(connection, Sql, new { }, null, token);
            var rows = (await grid.ReadAsync<AssumptionRow>()).ToList();
            var values = rows.ToDictionary(a => a.Key, a => a.Value);
            var gold = (await grid.ReadAsync<GoldRow>()).ToDictionary(g => g.Karat);
            var priced = gold.GetValueOrDefault(21) ?? gold.GetValueOrDefault(24);
            return new AssumptionSet(
                values.GetValueOrDefault(AssumptionKeys.Inflation),
                values.GetValueOrDefault(AssumptionKeys.ReferenceRate),
                values.GetValueOrDefault(AssumptionKeys.RiskFreeNet),
                Buckets.ToDictionary(b => b, b => values.GetValueOrDefault(AssumptionKeys.ReturnPrefix + WireEnums.ToText(b))),
                rows.ToDictionary(a => a.Key, a => new DatedRate(a.Value, a.AsOf)),
                gold.GetValueOrDefault(21)?.PricePerGram,
                gold.GetValueOrDefault(24)?.PricePerGram,
                priced?.PricedOn,
                priced?.Source);
        }, cancellationToken);
}
