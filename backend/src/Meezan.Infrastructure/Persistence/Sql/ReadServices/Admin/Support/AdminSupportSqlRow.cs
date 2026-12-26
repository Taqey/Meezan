using Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Support;

internal sealed class AdminSupportSqlRow
{
    public long Id { get; init; }
    public string UserId { get; init; } = string.Empty;
    public string? UserEmail { get; init; }
    public string Topic { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? About { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? HandledAt { get; init; }

    public AdminSupportMessageDto ToDto() => new(
        Id,
        UserId,
        UserEmail,
        Topic,
        Message,
        About,
        HandledAt is null ? "open" : "resolved",
        CreatedAt,
        HandledAt);
}
