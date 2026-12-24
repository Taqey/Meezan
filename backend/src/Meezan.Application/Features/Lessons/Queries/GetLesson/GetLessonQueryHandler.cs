using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Lessons.Queries.GetLesson;

public sealed class GetLessonQueryHandler(ILessonReadService lessons) : IRequestHandler<GetLessonQuery, ApiResponse<LessonDto>>
{
    public async Task<ApiResponse<LessonDto>> Handle(GetLessonQuery request, CancellationToken cancellationToken) =>
        await lessons.GetPublishedAsync(request.Slug, cancellationToken) is { } lesson ? ApiResponse<LessonDto>.Success(lesson, Messages.Done) : ApiResponse<LessonDto>.NotFound(Messages.LessonNotFound);
}
