using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Lessons.Queries.GetAdminLessons;

public sealed class GetAdminLessonsQueryHandler(ILessonReadService lessons) : IRequestHandler<GetAdminLessonsQuery, ApiResponse<PageDto<AdminLessonRowDto>>>
{
    public async Task<ApiResponse<PageDto<AdminLessonRowDto>>> Handle(GetAdminLessonsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<AdminLessonRowDto>>.Success(await lessons.GetAllAsync(request.Page, request.PageSize, cancellationToken), Messages.Done);
}
