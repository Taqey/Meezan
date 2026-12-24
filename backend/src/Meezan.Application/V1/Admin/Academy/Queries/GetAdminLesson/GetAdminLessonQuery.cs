using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Academy.Queries.GetAdminLesson;

public sealed record GetAdminLessonQuery(string Slug) : IRequest<ApiResponse<LessonBody>>;
