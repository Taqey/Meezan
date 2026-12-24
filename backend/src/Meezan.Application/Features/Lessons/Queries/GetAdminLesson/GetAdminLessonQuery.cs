using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Lessons.Common.Dtos;

namespace Meezan.Application.Features.Lessons.Queries.GetAdminLesson;

public sealed record GetAdminLessonQuery(string Slug) : IRequest<ApiResponse<LessonBody>>;
