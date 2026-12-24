using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Lessons.Queries.GetLesson;

public sealed record GetLessonQuery(string Slug) : IRequest<ApiResponse<LessonDto>>;
