using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Lessons.Common.Dtos;

namespace Meezan.Application.Features.Lessons.Queries.GetAdminLesson;

public sealed class GetAdminLessonQueryHandler(ILessonReadService lessons) : IRequestHandler<GetAdminLessonQuery, ApiResponse<LessonBody>>
{
    public async Task<ApiResponse<LessonBody>> Handle(GetAdminLessonQuery request, CancellationToken cancellationToken) =>
        await lessons.GetForEditingAsync(request.Slug, cancellationToken) is { } lesson ? ApiResponse<LessonBody>.Success(lesson, Messages.Done) : ApiResponse<LessonBody>.NotFound(Messages.LessonNotFound);
}
