using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Lessons.Commands.SaveLesson;

public sealed class SaveLessonCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<SaveLessonCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SaveLessonCommand request, CancellationToken cancellationToken)
    {
        var (slug, body, now) = (request.Slug, request.Body, time.UtcNow());
        work.Enqueue(new LessonSaved(
            slug, body.Track.Trim(), body.TrackTitleAr, body.TrackOrder, body.SortOrder, body.TitleAr.Trim(), body.TitleEn, body.SummaryAr, body.BodyAr, body.BodyEn, body.VisualKey, body.ActionRoute, body.ActionLabelAr,
            [.. body.Quiz.Select(q => new LessonQuestionLine(q.TextAr, q.TextEn, q.OptionsAr, q.OptionsEn ?? [], q.CorrectOption))], body.IsPublished, now));
        work.RecordChange(currentUser, now, AuditEntities.Lesson, slug, null, new { body.TitleAr, body.Track, body.TrackOrder, body.SortOrder, body.IsPublished, Questions = body.Quiz.Count, Letters = body.BodyAr.Length });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
