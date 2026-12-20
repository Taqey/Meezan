using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Queries.GetLessonBySlug;

public sealed record GetLessonBySlugQuery(string Slug) : IRequest<ApiResponse<LearningLessonDto>>;
