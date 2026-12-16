using Dapper;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Profile;

namespace Meezan.Infrastructure.Persistence.Dapper.Queries;

public sealed class DapperUserProfileReadQuery : IUserProfileReadQuery
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public DapperUserProfileReadQuery(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<UserProfileDto> GetProfileAsync(string userId, CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = """
            SELECT TOP (1) ProfileJson, FavoritesJson, CompletedLessonsJson, UpdatedAtUtc
            FROM UserFinancialProfiles
            WHERE UserId = @UserId
            """;
        var row = await conn.QueryFirstOrDefaultAsync<ProfileRow>(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: ct));
        return row is null
            ? new UserProfileDto(false, "{}", "[]", "[]", null)
            : new UserProfileDto(true, row.ProfileJson, row.FavoritesJson, row.CompletedLessonsJson, row.UpdatedAtUtc);
    }

    public async Task<IReadOnlyList<UserHoldingDto>> GetHoldingsAsync(string userId, CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = """
            SELECT Id, UserId, Bucket, AssetName, CurrentValueEgp, Notes, UpdatedAtUtc
            FROM UserPortfolioHoldings
            WHERE UserId = @UserId
            ORDER BY CurrentValueEgp DESC
            """;
        var rows = await conn.QueryAsync<UserHoldingDto>(new CommandDefinition(sql, new { UserId = userId }, cancellationToken: ct));
        return rows.AsList();
    }

    private sealed class ProfileRow
    {
        public string ProfileJson { get; set; } = "{}";
        public string FavoritesJson { get; set; } = "[]";
        public string CompletedLessonsJson { get; set; } = "[]";
        public DateTime? UpdatedAtUtc { get; set; }
    }
}
