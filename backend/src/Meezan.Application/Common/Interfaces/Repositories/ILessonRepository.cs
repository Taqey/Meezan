using Meezan.Domain.Entities.Users;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface ILessonRepository
{
    Task<LessonProgress?> GetProgressAsync(string userId, string lessonSlug, CancellationToken cancellationToken = default);
    void Add(LessonProgress progress);
}
