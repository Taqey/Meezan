namespace Meezan.Application.Common.Interfaces.Queries.Learning;

public interface ILearningReadQuery
{
    Task<IReadOnlyList<LearningLessonDto>> GetPublishedAsync(CancellationToken ct = default);
    Task<LearningLessonDto?> GetPublishedBySlugAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<LearningLessonDto>> GetAllAdminAsync(CancellationToken ct = default);
}
