namespace Meezan.Application.V1.Contracts.Academy;

public sealed record LessonRowDto(string Slug, string Track, int TrackOrder, int SortOrder, string Title, string? TrackTitle = null, string? Summary = null);
