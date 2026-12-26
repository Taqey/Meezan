using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Support;

internal sealed class SupportAdminReadService(ISqlConnectionFactory connections) : ISupportAdminReadService
{
    private const string FilteredSql = """
        FROM app.SupportMessages m
        LEFT JOIN [identity].[Users] u ON u.Id = m.UserId
        WHERE (@Status IS NULL
               OR (@Status = 'open' AND m.HandledAt IS NULL)
               OR (@Status IN ('resolved', 'closed') AND m.HandledAt IS NOT NULL))
          AND (@Topic IS NULL OR m.Topic = @Topic)
          AND (@Like IS NULL
               OR m.Message LIKE @Like ESCAPE '\'
               OR m.About LIKE @Like ESCAPE '\'
               OR u.Email LIKE @Like ESCAPE '\')
        """;

    private const string MessagesSql = """
        SELECT m.Id,
               m.UserId,
               u.Email AS UserEmail,
               m.Topic,
               m.Message,
               m.About,
               m.CreatedAt,
               m.HandledAt
        """ + "\n" + FilteredSql + """

        ORDER BY CASE WHEN m.HandledAt IS NULL THEN 0 ELSE 1 END, m.CreatedAt DESC
        OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;

        SELECT COUNT(*)
        """ + "\n" + FilteredSql + ";";

    public async Task<PageDto<AdminSupportMessageDto>> GetMessagesAsync(
        string? status,
        string? topic,
        string? q,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await connections.OpenAsync(cancellationToken);
        var parameters = new
        {
            Status = string.IsNullOrWhiteSpace(status) ? null : status.Trim().ToLowerInvariant(),
            Topic = string.IsNullOrWhiteSpace(topic) ? null : topic.Trim(),
            Like = LikePattern.Contains(q),
            Skip = (page - 1) * pageSize,
            Take = pageSize
        };
        await using var grid = await ReadSql.QueryManyAsync(connection, MessagesSql, parameters, null, cancellationToken);
        var rows = (await grid.ReadAsync<AdminSupportSqlRow>()).Select(x => x.ToDto()).ToList();
        return new(rows, page, pageSize, await grid.ReadSingleAsync<int>());
    }
}
