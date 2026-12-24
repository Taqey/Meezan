using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Persistence.Sql.Repositories;

internal sealed class LessonRepository(MeezanDbContext context) : ILessonRepository
{
    public Task<LessonProgress?> GetProgressAsync(string userId, string lessonSlug, CancellationToken cancellationToken = default) =>
        context.LessonProgress.SingleOrDefaultAsync(x => x.UserId == userId && x.LessonSlug == lessonSlug, cancellationToken);

    public void Add(LessonProgress progress) => context.Add(progress);
}
