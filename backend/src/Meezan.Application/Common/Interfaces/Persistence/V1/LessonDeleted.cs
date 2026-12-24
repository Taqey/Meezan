namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public sealed record LessonDeleted(string Slug) : OutboxEvent;
