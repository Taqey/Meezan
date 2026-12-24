using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Academy;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Academy.Queries.GetLessons;

public sealed record GetLessonsQuery(int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<LessonRowDto>>>;
