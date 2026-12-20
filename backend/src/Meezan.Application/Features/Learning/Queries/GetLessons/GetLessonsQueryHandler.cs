using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Queries.GetLessons;

public sealed class GetLessonsQueryHandler
    : IRequestHandler<GetLessonsQuery, ApiResponse<PaginationDto<LearningLessonDto>>>
{
    private readonly ILearningReadQuery _readQuery;

    public GetLessonsQueryHandler(ILearningReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<PaginationDto<LearningLessonDto>>> Handle(
        GetLessonsQuery request,
        CancellationToken cancellationToken)
    {
        var items = (await _readQuery.GetPublishedAsync(cancellationToken)).ToList();
        return ApiResponse<PaginationDto<LearningLessonDto>>.Success(new PaginationDto<LearningLessonDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count > 0 ? 1 : 0,
            Items = items
        });
    }
}
