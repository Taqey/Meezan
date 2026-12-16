using Meezan.Domain.Entities;

namespace Meezan.Application.Common.Interfaces.Repositories.Learning;

public interface ILearningLessonRepository
{
    Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default);
    Task<LearningLesson?> GetByIdAsync(int id, CancellationToken ct = default);
    void Add(LearningLesson lesson);
    void Remove(LearningLesson lesson);
}
