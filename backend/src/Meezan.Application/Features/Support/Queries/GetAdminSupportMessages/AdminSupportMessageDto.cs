namespace Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;

public sealed record AdminSupportMessageDto(
    long Id,
    string UserId,
    string? UserEmail,
    string Topic,
    string Message,
    string? About,
    string Status,
    DateTime CreatedAt,
    DateTime? HandledAt);
