using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Queries.GetLessonBySlug;

public sealed class GetLessonBySlugQueryHandler
    : IRequestHandler<GetLessonBySlugQuery, ApiResponse<LearningLessonDto>>
{
    private readonly ILearningReadQuery _readQuery;

    public GetLessonBySlugQueryHandler(ILearningReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<LearningLessonDto>> Handle(
        GetLessonBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var item = await _readQuery.GetPublishedBySlugAsync(request.Slug, cancellationToken);
        return item is null
            ? ApiResponse<LearningLessonDto>.Failure("Lesson not found.")
            : ApiResponse<LearningLessonDto>.Success(item);
    }
}
