using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Lessons.Commands.DeleteLesson;

public sealed class DeleteLessonCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DeleteLessonCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteLessonCommand request, CancellationToken cancellationToken)
    {
        work.Enqueue(new LessonDeleted(request.Slug));
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.Lesson, request.Slug, null, new { Deleted = true });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
