using Meezan.Application.V1.Contracts.Academy;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Academy.ReadServices;

public interface ILessonReadService
{
    /// <summary>Published lessons in the order of the tracks, without their text.</summary>
    Task<PageDto<LessonRowDto>> GetPublishedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<LessonDto?> GetPublishedAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Drafts included.</summary>
    Task<PageDto<AdminLessonRowDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<LessonBody?> GetForEditingAsync(string slug, CancellationToken cancellationToken = default);
}
