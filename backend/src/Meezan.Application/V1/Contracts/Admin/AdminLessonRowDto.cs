namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminLessonRowDto(string Slug, string Track, int TrackOrder, int SortOrder, string TitleAr, bool IsPublished, int Questions, DateTime UpdatedAt);
