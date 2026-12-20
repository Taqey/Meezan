using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Queries.GetAdminLessons;

public sealed record GetAdminLessonsQuery : IRequest<ApiResponse<PaginationDto<LearningLessonDto>>>;
