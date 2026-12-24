using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Lessons.Queries.GetLessons;

public sealed class GetLessonsQueryHandler(ILessonReadService lessons) : IRequestHandler<GetLessonsQuery, ApiResponse<PageDto<LessonRowDto>>>
{
    public async Task<ApiResponse<PageDto<LessonRowDto>>> Handle(GetLessonsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<LessonRowDto>>.Success(await lessons.GetPublishedAsync(request.Page, request.PageSize, cancellationToken), Messages.Done);
}
