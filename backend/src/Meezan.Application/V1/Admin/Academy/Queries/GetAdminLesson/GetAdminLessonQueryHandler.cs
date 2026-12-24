using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Academy.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Academy.Queries.GetAdminLesson;

public sealed class GetAdminLessonQueryHandler(ILessonReadService lessons) : IRequestHandler<GetAdminLessonQuery, ApiResponse<LessonBody>>
{
    public async Task<ApiResponse<LessonBody>> Handle(GetAdminLessonQuery request, CancellationToken cancellationToken) =>
        await lessons.GetForEditingAsync(request.Slug, cancellationToken) is { } lesson ? ApiResponse<LessonBody>.Success(lesson, Messages.Done) : ApiResponse<LessonBody>.NotFound(Messages.LessonNotFound);
}
