using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Academy.Queries.GetAdminLessons;

public sealed record GetAdminLessonsQuery(int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<AdminLessonRowDto>>>;
