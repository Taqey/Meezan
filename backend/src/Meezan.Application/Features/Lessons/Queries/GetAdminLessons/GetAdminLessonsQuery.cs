using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Lessons.Queries.GetAdminLessons;

public sealed record GetAdminLessonsQuery(int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<AdminLessonRowDto>>>;
