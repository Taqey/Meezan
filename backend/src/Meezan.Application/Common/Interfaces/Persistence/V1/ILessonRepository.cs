using Meezan.Domain.App;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface ILessonRepository
{
    Task<LessonProgress?> GetProgressAsync(string userId, string lessonSlug, CancellationToken cancellationToken = default);
    void Add(LessonProgress progress);
}
