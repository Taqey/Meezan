using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Academy.Commands.DeleteLesson;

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
