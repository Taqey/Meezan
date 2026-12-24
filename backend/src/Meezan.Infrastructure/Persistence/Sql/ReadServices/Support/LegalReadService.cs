using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Features.Support.Queries.GetLegal;
using Meezan.Domain.Enums.Platform;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using System.Text.Json;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Support;

internal sealed class LegalReadService(ISqlConnectionFactory connections, IAppCache cache) : ILegalReadService
{
    private const string Sql = """
        SELECT TOP (1) d.Version, CASE WHEN @Lang = 'en' THEN d.SectionsEn ELSE d.SectionsAr END AS Sections
        FROM app.LegalDocuments d WHERE d.Kind = @Kind ORDER BY d.Version DESC;
        """;

    public async Task<LegalDocumentDto?> GetAsync(LegalKind kind, CancellationToken cancellationToken = default)
    {
        var language = ReadSql.Language;
        return await cache.ReadAsync<LegalDocumentDto?>(connections, $"legal:{kind}:{language}", CachePolicy.Reference, [CacheTags.Legal], async (connection, token) =>
            await ReadSql.FirstAsync<LegalRow>(connection, Sql, new { Kind = WireEnums.ToText(kind), Lang = language }, token) is { } row
                ? new(kind, row.Version, JsonSerializer.Deserialize<List<LegalSectionDto>>(row.Sections, JsonSerializerOptions.Web)!)
                : null, cancellationToken);
    }
}
