using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Academy.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Academy;

namespace Meezan.Application.V1.Academy.Queries.GetLesson;

public sealed class GetLessonQueryHandler(ILessonReadService lessons) : IRequestHandler<GetLessonQuery, ApiResponse<LessonDto>>
{
    public async Task<ApiResponse<LessonDto>> Handle(GetLessonQuery request, CancellationToken cancellationToken) =>
        await lessons.GetPublishedAsync(request.Slug, cancellationToken) is { } lesson ? ApiResponse<LessonDto>.Success(lesson, Messages.Done) : ApiResponse<LessonDto>.NotFound(Messages.LessonNotFound);
}
