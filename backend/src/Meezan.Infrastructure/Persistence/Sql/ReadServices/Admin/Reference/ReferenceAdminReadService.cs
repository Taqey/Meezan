using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Settings.Queries.GetReference;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Reference;

internal sealed class ReferenceAdminReadService(ISqlConnectionFactory connections) : IReferenceAdminReadService
{
    private const string Sql = """
        SELECT a.[Key], a.Value, a.AsOf, a.UpdatedAt, a.Source, a.UpdatedBy FROM assistant.Assumptions a ORDER BY a.[Key];
        SELECT CAST(g.Karat AS int) AS Karat, g.PricePerGram, g.PricedOn, g.Source, g.UpdatedAt, g.BuyPerGram, g.PricedAt FROM market.GoldQuotes g ORDER BY g.Karat;
        """;

    public async Task<AdminReferenceDto> GetAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        await using var grid = await ReadSql.QueryManyAsync(connection, Sql, new { }, null, cancellationToken);
        return new([.. await grid.ReadAsync<AdminAssumptionDto>()], [.. await grid.ReadAsync<AdminGoldDto>()]);
    }
}
