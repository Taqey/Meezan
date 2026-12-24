using Meezan.Application.Common.Models;
using Meezan.Application.Features.Lessons.Common.Dtos;
using Meezan.Application.Features.Lessons.Queries.GetAdminLessons;
using Meezan.Application.Features.Lessons.Queries.GetLesson;
using Meezan.Application.Features.Lessons.Queries.GetLessons;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface ILessonReadService
{
    /// <summary>Published lessons in the order of the tracks, without their text.</summary>
    Task<PageDto<LessonRowDto>> GetPublishedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<LessonDto?> GetPublishedAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Drafts included.</summary>
    Task<PageDto<AdminLessonRowDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<LessonBody?> GetForEditingAsync(string slug, CancellationToken cancellationToken = default);
}
