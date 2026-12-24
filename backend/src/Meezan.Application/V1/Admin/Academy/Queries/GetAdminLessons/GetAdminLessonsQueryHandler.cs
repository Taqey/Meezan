using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Academy.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Academy.Queries.GetAdminLessons;

public sealed class GetAdminLessonsQueryHandler(ILessonReadService lessons) : IRequestHandler<GetAdminLessonsQuery, ApiResponse<PageDto<AdminLessonRowDto>>>
{
    public async Task<ApiResponse<PageDto<AdminLessonRowDto>>> Handle(GetAdminLessonsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<AdminLessonRowDto>>.Success(await lessons.GetAllAsync(request.Page, request.PageSize, cancellationToken), Messages.Done);
}
