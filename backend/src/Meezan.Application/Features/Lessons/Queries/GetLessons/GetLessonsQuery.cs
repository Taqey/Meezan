using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Lessons.Queries.GetLessons;

public sealed record GetLessonsQuery(int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<LessonRowDto>>>;
