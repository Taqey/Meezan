using Dapper;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Settings;

namespace Meezan.Infrastructure.Persistence.Dapper.Queries;

public sealed class DapperSiteSettingsReadQuery : ISiteSettingsReadQuery
{
    private const string PublicCacheKey = "v1:settings:public";

    private static readonly Dictionary<string, string> PublicDefaults = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ASSISTANT_INFLATION_RATE"] = "14.5",
        ["ASSISTANT_DEBT_REF_RATE"] = "20.0",
        ["ASSISTANT_DEBT_MARGIN"] = "3.0",
        ["ASSISTANT_DTI_GREEN"] = "36",
        ["ASSISTANT_DTI_YELLOW"] = "43",
        ["ASSISTANT_DTI_ORANGE"] = "50",
        ["ASSISTANT_RET_FI"] = "21.0",
        ["ASSISTANT_RET_INDEX"] = "30.0",
        ["ASSISTANT_RET_GOLD"] = "15.0",
        ["PUBLIC_RISK_FREE_RATE_NET"] = "20.0",
        ["PUBLIC_RISK_FREE_RATE_GROSS"] = "25.0"
    };

    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly IMarketCacheService _cache;

    public DapperSiteSettingsReadQuery(ISqlConnectionFactory connectionFactory, IMarketCacheService cache)
    {
        _connectionFactory = connectionFactory;
        _cache = cache;
    }

    public async Task<Dictionary<string, string>> GetPublicSettingsAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrSetAsync(
            PublicCacheKey,
            async token =>
            {
                var result = new Dictionary<string, string>(PublicDefaults, StringComparer.OrdinalIgnoreCase);
                using var conn = await _connectionFactory.CreateOpenConnectionAsync(token);
                const string sql = """
                    SELECT [Key], [Value]
                    FROM SystemSettings
                    WHERE [Key] LIKE N'ASSISTANT[_]%'
                       OR [Key] LIKE N'PUBLIC[_]%'
                       OR [Key] = N'USD_EGP_RATE'
                       OR [Key] = N'التضخم'
                    """;
                var rows = (await conn.QueryAsync<KeyValRow>(new CommandDefinition(sql, cancellationToken: token))).AsList();
                foreach (var r in rows)
                {
                    result[r.Key] = r.Value;
                }

                if (result.TryGetValue("التضخم", out var arabicInflation) &&
                    !string.IsNullOrWhiteSpace(arabicInflation) &&
                    !rows.Any(s => string.Equals(s.Key, "ASSISTANT_INFLATION_RATE", StringComparison.OrdinalIgnoreCase)))
                {
                    result["ASSISTANT_INFLATION_RATE"] = arabicInflation;
                }

                return result;
            },
            TimeSpan.FromMinutes(10),
            TimeSpan.FromDays(7),
            ct);
    }

    public async Task<IReadOnlyList<SystemSettingDto>> GetAllAsync(CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = """
            SELECT Id, [Key], [Value], Description, UpdatedAt
            FROM SystemSettings
            ORDER BY [Key]
            """;
        var rows = await conn.QueryAsync<SystemSettingDto>(new CommandDefinition(sql, cancellationToken: ct));
        return rows.AsList();
    }

    private sealed class KeyValRow
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
