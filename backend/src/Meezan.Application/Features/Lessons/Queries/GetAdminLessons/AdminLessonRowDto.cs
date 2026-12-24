namespace Meezan.Application.Features.Lessons.Queries.GetAdminLessons;

public sealed record AdminLessonRowDto(string Slug, string Track, int TrackOrder, int SortOrder, string TitleAr, bool IsPublished, int Questions, DateTime UpdatedAt);
