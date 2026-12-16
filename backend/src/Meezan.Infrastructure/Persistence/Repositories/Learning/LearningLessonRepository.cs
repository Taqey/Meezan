using Meezan.Application.Common.Interfaces.Repositories.Learning;
using Meezan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Repositories.Learning;

public sealed class LearningLessonRepository : ILearningLessonRepository
{
    private readonly ApplicationDbContext _db;

    public LearningLessonRepository(ApplicationDbContext db) => _db = db;

    public Task<bool> SlugExistsAsync(string slug, CancellationToken ct = default) =>
        _db.LearningLessons.AnyAsync(l => l.Slug == slug, ct);

    public Task<LearningLesson?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.LearningLessons.FirstOrDefaultAsync(l => l.Id == id, ct);

    public void Add(LearningLesson lesson) => _db.LearningLessons.Add(lesson);
    public void Remove(LearningLesson lesson) => _db.LearningLessons.Remove(lesson);
}
