using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Queries.GetAdminLessons;

public sealed class GetAdminLessonsQueryHandler
    : IRequestHandler<GetAdminLessonsQuery, ApiResponse<PaginationDto<LearningLessonDto>>>
{
    private readonly ILearningReadQuery _readQuery;

    public GetAdminLessonsQueryHandler(ILearningReadQuery readQuery)
    {
        _readQuery = readQuery;
    }

    public async Task<ApiResponse<PaginationDto<LearningLessonDto>>> Handle(
        GetAdminLessonsQuery request,
        CancellationToken cancellationToken)
    {
        var items = (await _readQuery.GetAllAdminAsync(cancellationToken)).ToList();
        return ApiResponse<PaginationDto<LearningLessonDto>>.Success(new PaginationDto<LearningLessonDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count > 0 ? 1 : 0,
            Items = items
        });
    }
}
