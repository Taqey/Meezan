using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Academy.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Academy;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Academy.Queries.GetLessons;

public sealed class GetLessonsQueryHandler(ILessonReadService lessons) : IRequestHandler<GetLessonsQuery, ApiResponse<PageDto<LessonRowDto>>>
{
    public async Task<ApiResponse<PageDto<LessonRowDto>>> Handle(GetLessonsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<LessonRowDto>>.Success(await lessons.GetPublishedAsync(request.Page, request.PageSize, cancellationToken), Messages.Done);
}
