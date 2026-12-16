using Dapper;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Learning;

namespace Meezan.Infrastructure.Persistence.Dapper.Queries;

public sealed class DapperLearningReadQuery : ILearningReadQuery
{
    private const string PublishedCacheKey = "v1:learn:published";
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly IMarketCacheService _cache;

    public DapperLearningReadQuery(ISqlConnectionFactory connectionFactory, IMarketCacheService cache)
    {
        _connectionFactory = connectionFactory;
        _cache = cache;
    }

    public async Task<IReadOnlyList<LearningLessonDto>> GetPublishedAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrSetAsync<IReadOnlyList<LearningLessonDto>>(
            PublishedCacheKey,
            async token =>
            {
                using var conn = await _connectionFactory.CreateOpenConnectionAsync(token);
                const string sql = """
                    SELECT Id, Slug, TrackKey, TrackTitleAr, TrackOrder, LessonOrder,
                           TitleAr, SummaryAr, ContentMarkdown, VisualKey, QuizJson,
                           ActionRoute, ActionLabelAr, IsPublished, UpdatedAtUtc
                    FROM LearningLessons
                    WHERE IsPublished = 1
                    ORDER BY TrackOrder, LessonOrder
                    """;
                var rows = await conn.QueryAsync<LearningLessonDto>(new CommandDefinition(sql, cancellationToken: token));
                return rows.AsList();
            },
            TimeSpan.FromMinutes(10),
            TimeSpan.FromDays(7),
            ct);
    }

    public async Task<LearningLessonDto?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = """
            SELECT TOP (1) Id, Slug, TrackKey, TrackTitleAr, TrackOrder, LessonOrder,
                   TitleAr, SummaryAr, ContentMarkdown, VisualKey, QuizJson,
                   ActionRoute, ActionLabelAr, IsPublished, UpdatedAtUtc
            FROM LearningLessons
            WHERE Slug = @Slug AND IsPublished = 1
            """;
        return await conn.QueryFirstOrDefaultAsync<LearningLessonDto>(new CommandDefinition(sql, new { Slug = slug }, cancellationToken: ct));
    }

    public async Task<IReadOnlyList<LearningLessonDto>> GetAllAdminAsync(CancellationToken ct = default)
    {
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);
        const string sql = """
            SELECT Id, Slug, TrackKey, TrackTitleAr, TrackOrder, LessonOrder,
                   TitleAr, SummaryAr, ContentMarkdown, VisualKey, QuizJson,
                   ActionRoute, ActionLabelAr, IsPublished, UpdatedAtUtc
            FROM LearningLessons
            ORDER BY TrackOrder, LessonOrder
            """;
        var rows = await conn.QueryAsync<LearningLessonDto>(new CommandDefinition(sql, cancellationToken: ct));
        return rows.AsList();
    }
}
