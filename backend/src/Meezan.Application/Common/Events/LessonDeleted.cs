namespace Meezan.Application.Common.Events;

public sealed record LessonDeleted(string Slug) : OutboxEvent;
